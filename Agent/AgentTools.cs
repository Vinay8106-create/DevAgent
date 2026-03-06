using DevAgent.CodeAnalysis;
using DevAgent.Tools;

namespace DevAgent.Agent
{
    public class AgentTools
    {
        private readonly FileSystemTools _fileTools;
        private readonly string _repoRoot = @"D:\DevAgent\DevAgent";

        public AgentTools(FileSystemTools fileTools)
        {
            _fileTools = fileTools;
        }

        public string Execute(string tool, string input, string repoPath)
        {
            return tool switch
            {
                "search_files" => _fileTools.SearchFiles(repoPath, input),
                "read_file" => _fileTools.ReadFile(input),
                "list_files" => _fileTools.ListFiles(repoPath),
                _ => "Unknown tool"
            };
        }

        public string SearchMethod(List<FileIndex> index, string methodName)
        {
            var matches = index
                .Where(f => f.Methods.Any(m => m.Contains(methodName)))
                .Select(f => f.FilePath);

            return string.Join("\n", matches);
        }
    }
}