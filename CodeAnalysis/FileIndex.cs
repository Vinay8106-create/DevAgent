namespace DevAgent.CodeAnalysis
{
    public class FileIndex
    {
        public string FilePath { get; set; } = "";

        public string ClassName { get; set; } = "";

        public List<string> Methods { get; set; } = new();

        public List<string> Dependencies { get; set; } = new();
    }
}