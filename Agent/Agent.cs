using DevAgent.CodeAnalysis;
using DevAgent.LLM;
using DevAgent.Memory;
using DevAgent.Monitoring;
using DevAgent.Tools;

namespace DevAgent.Agent
{
    public class Agent
    {
        private readonly FileSystemTools _fileTools;
        private readonly OllamaClient _llm;
        private readonly AgentTools _agentTools;
        private readonly PerformanceTracker _performanceTracker;

        private readonly EmbeddingClient _embedding = new();
        private readonly VectorMemory _memory = new();


        private readonly string _repoPath = @"D:\DevAgent\DevAgent";

        private const int MAX_STEPS = 6;

        public Agent(FileSystemTools fileTools, OllamaClient llm, AgentTools agentTools,
            PerformanceTracker performanceTracker)
        {
            _fileTools = fileTools;
            _llm = llm;
            _agentTools = agentTools;
            _performanceTracker = performanceTracker;
        }

        public async Task Run()
        {
            var indexer = new RepositoryIndexer();
            var repoIndex = indexer.IndexRepository(_repoPath);

            Console.WriteLine($"Indexed {repoIndex.Count} files");

            var chunker = new CodeChunker();

            foreach (var file in repoIndex)
            {
                var content = File.ReadAllText(file.FilePath);

                var chunks = chunker.ChunkFile(content);

                foreach (var chunk in chunks)
                {
                    var vector = await _embedding.CreateEmbedding(chunk);

                    _memory.Store(
                        chunk,
                        vector,
                        file.FilePath,
                        file.ClassName
                    );
                }
            }

            Console.WriteLine($"Vector memory contains {_memory.Count()} chunks");

            while (true)
            {
                Console.Write("You: ");
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                await RunAgentLoop(input);
            }
        }

        private async Task RunAgentLoop(string userRequest)
        {
            var context = $"User request: {userRequest}";
            int step = 0;

            while (step < MAX_STEPS)
            {
                step++;

                var thought = await Think(context);

                if (thought.StartsWith("TOOL:"))
                {
                    var lines = thought.Split('\n');

                    var tool = lines[0].Replace("TOOL:", "").Trim();
                    var toolInput = lines.Length > 1
                        ? lines[1].Replace("INPUT:", "").Trim()
                        : "";

                    Console.WriteLine($"Agent decided to use tool: {tool}");

                    var result = _agentTools.Execute(tool, toolInput, _repoPath);

                    if (result.Length > 2000)
                        result = result.Substring(0, 2000);

                    Console.WriteLine("Tool result:");
                    Console.WriteLine(result);

                    context += $"\nTool used: {tool}\nTool result: {result}\n";
                }
                else if (thought.StartsWith("FINAL:"))
                {
                    var answer = thought.Replace("FINAL:", "").Trim();

                    Console.WriteLine("Agent:");
                    Console.WriteLine(answer);
                    return;
                }
                else
                {
                    Console.WriteLine(thought);
                    return;
                }
            }

            Console.WriteLine("Agent stopped (max reasoning steps reached).");
        }

        private async Task<string> Think(string context)
        {
            var prompt = $"""
            You are an AI developer assistant analyzing a C# codebase.

            You can use tools.

            Available tools:

            search_files(keyword)
            read_file(path)
            list_files(directory)

            When you need information use EXACT format:

            TOOL: tool_name
            INPUT: value

            When you know the answer respond:

            FINAL: answer

            Context:
            {context}
            """;

            string response;
            using (_performanceTracker.Track("LLM inference"))
            {
                response = await _llm.Ask(prompt);
            }

            return response.Trim();
        }
    }
}