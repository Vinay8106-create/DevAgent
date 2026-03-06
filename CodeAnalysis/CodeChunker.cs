using System.Text.RegularExpressions;

namespace DevAgent.CodeAnalysis
{
    public class CodeChunker
    {
        public List<string> ChunkFile(string code)
        {
            var chunks = new List<string>();

            var matches = Regex.Matches(
                code,
                @"(public|private|protected|internal)\s+.*?\{[\s\S]*?\}"
            );

            foreach (Match match in matches)
            {
                chunks.Add(match.Value);
            }

            if (chunks.Count == 0)
            {
                chunks.Add(code);
            }

            return chunks;
        }
    }
}