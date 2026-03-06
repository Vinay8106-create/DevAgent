using DevAgent.CodeAnalysis;
using DevAgent.LLM;
using DevAgent.Monitoring;
using DevAgent.Tools;

namespace DevAgent
{
    public class Agent
    {
        private readonly FileSystemTools _fileTools;
        private readonly OllamaClient _llm;
        private readonly AgentTools _agentTools;
        private readonly PerformanceTracker _performanceTracker;

        private readonly string _repoPath = @"D:\DevAgent\DevAgent";

        public Agent(FileSystemTools fileTools, OllamaClient llm, AgentTools agentTools, PerformanceTracker performanceTracker)
        {
            _fileTools = fileTools;
            _llm = llm;
            _agentTools = agentTools;
            _performanceTracker = performanceTracker;
        }

        public async Task Run()
        {
            // STEP 1 — Index repository
            var indexer = new RepositoryIndexer();  // it will separates the codebase files based on controller, methods, services ....like that
            var repoIndex = indexer.IndexRepository(_repoPath);

            Console.WriteLine($"Indexed {repoIndex.Count} files");

            // STEP 2 — Interaction loop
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

            while (true)
            {
                var thought = await Think(context);

                if (thought.StartsWith("TOOL:"))
                {
                    var lines = thought.Split('\n');

                    var tool = lines[0].Replace("TOOL:", "").Trim();
                    var toolInput = lines.Length > 1
                        ? lines[1].Replace("INPUT:", "").Trim()
                        : "";

                    Console.WriteLine($"Agent decided to use tool: {tool}");

                    var result = _agentTools.Execute(tool, toolInput);

                    Console.WriteLine("Tool result:");
                    Console.WriteLine(result);

                    // Feed tool result back into context
                    context += $"\nTool used: {tool}\nTool result: {result}\n";
                }
                else if (thought.StartsWith("FINAL:"))
                {
                    var answer = thought.Replace("FINAL:", "").Trim();

                    Console.WriteLine("Agent:");
                    Console.WriteLine(answer);

                    break;
                }
                else
                {
                    Console.WriteLine(thought);
                    break;
                }
            }
        }

        private async Task<string> Think(string context)
        {
            var prompt = $"""
            You are an AI developer assistant that can analyze a C# codebase.

            You have access to tools.

            Available tools:

            search_methods(methodName)
            Finds which files implement a method.

            search_files(keyword)
            Searches files.

            read_file(path)
            Reads file contents.

            list_files(directory)
            Lists files.

            When you need information use EXACT format:
    
            TOOL: tool_name
            INPUT: value

            When you know the answer respond:

            FINAL: answer

            Context:
            {context}
            """;

            _performanceTracker.Start();
            var response = await _llm.Ask(prompt);
            _performanceTracker.Stop("LLM inference");

            return response.Trim();
        }
    }
}