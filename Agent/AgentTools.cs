using DevAgent.CodeAnalysis;
using DevAgent.Tools;

namespace DevAgent
{
    // this class acts like a tool router
    public class AgentTools
    {
        private readonly FileSystemTools _fileTools = new();

        public string Execute(string tool, string input)
        {
            return tool switch
            {
                "search_files" => _fileTools.SearchFiles(@"D:\DevAgent\DevAgent", input),
                "read_file" => _fileTools.ReadFile(input),
                "list_files" => _fileTools.ListFiles(input),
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
