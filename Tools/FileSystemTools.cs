/* This tool gives the agent three abilities:

• list files
• read file contents
• search files    */

using System.Text;

namespace DevAgent.Tools
{
    public class FileSystemTools
    {
        // 1. List Files
        // 2. Read File
        // 3. Search Files

        public string ListFiles(string directory)
        {
            if (!Directory.Exists(directory))
            {
                return "Directory Not Found.";
            }

            var files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);  // SearchOption.AllDirectories : it will search even in sub folders

            return string.Join("\n", files);    // return all the files as a single string
        }

        public string ReadFile(string path)
        {
            if (!File.Exists(path))
            {
                return "File Not Found.";
            }

            return File.ReadAllText(path);
        }

        public string SearchFiles(string directory, string keyword)
        {
            if (!Directory.Exists(directory))
            {
                return "Directory Not Found.";
            }

            var result = new StringBuilder();
            var files = Directory.GetFiles(directory, "*.cs", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                var content = File.ReadAllText(file);

                if (content.Contains(keyword, StringComparison.OrdinalIgnoreCase))  // checkd keyword with all .cs files
                {
                    result.AppendLine(file);  // If keyword found → add that file path to result with a new line
                }
            }

            if (result.Length == 0)
            {
                return "No files found containing keyword: " + keyword;
            }

            return result.ToString();
        }
    }
}
