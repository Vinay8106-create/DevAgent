using System.Text.RegularExpressions;

namespace DevAgent.CodeAnalysis
{
    public class RepositoryIndexer
    {
        public List<FileIndex> IndexRepository(string root)
        {
            var files = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories);
            var result = new List<FileIndex>();

            foreach (var file in files)
            {
                var content = File.ReadAllText(file);

                var methods = ExtractMethods(content);
                var dependencies = ExtractDependencies(content);


                result.Add(new FileIndex
                {
                    FilePath = file,
                    ClassName = className,
                    Methods = methods,
                    Dependencies = dependencies
                });
            }

            return result;
        }

        private List<string> ExtractMethods(string code)
        {
            var matches = Regex.Matches(code, @"public\s+\w+\s+(\w+)\(");

            return matches
                .Select(m => m.Groups[1].Value)
                .ToList();
        }

        private string ExtractClassName(string code)
        {
            var match = Regex.Match(code, @"class\s+(\w+)");
            return match.Success ? match.Groups[1].Value : "UnknownClass";
        }

        private List<string> ExtractDependencies(string code)
        {
            var matches = Regex.Matches(code, @"I\w+");

            return matches
                .Select(m => m.Value)
                .Distinct()
                .ToList();
        }
    }
}
