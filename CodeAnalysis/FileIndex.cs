namespace DevAgent.CodeAnalysis
{
    public class FileIndex
    {
        public string FilePath { get; set; }
        public List<string> Methods { get; set; }
        public List<string> Dependencies { get; set; }
        public string ClassName { get; set; }
    }
}
