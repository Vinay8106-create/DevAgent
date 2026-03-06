namespace DevAgent.Memory
{
    public class MemoryChunk
    {
        public string Text { get; set; } = "";
        public float[] Vector { get; set; } = Array.Empty<float>();

        public string FilePath { get; set; } = "";
        public string ClassName { get; set; } = "";
        public string MethodName { get; set; } = "";
    }

    public class VectorMemory
    {
        private readonly List<MemoryChunk> _memory = new();

        // Store new chunk
        public void Store(
            string text,
            float[] vector,
            string filePath = "",
            string className = "",
            string methodName = "")
        {
            if (vector == null || vector.Length == 0)
                return;

            _memory.Add(new MemoryChunk
            {
                Text = text,
                Vector = vector,
                FilePath = filePath,
                ClassName = className,
                MethodName = methodName
            });
        }

        // Retrieve Top-K similar chunks
        public List<MemoryChunk> Search(float[] queryVector, int topK = 5)
        {
            if (queryVector == null || queryVector.Length == 0)
                return new List<MemoryChunk>();

            var scored = new List<(MemoryChunk Chunk, double Score)>();

            foreach (var item in _memory)
            {
                if (item.Vector.Length != queryVector.Length)
                    continue;

                var score = CosineSimilarity(queryVector, item.Vector);
                scored.Add((item, score));
            }

            return scored
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => x.Chunk)
                .ToList();
        }

        // Core similarity function
        private double CosineSimilarity(float[] v1, float[] v2)
        {
            double dot = 0;
            double mag1 = 0;
            double mag2 = 0;

            for (int i = 0; i < v1.Length; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += v1[i] * v1[i];
                mag2 += v2[i] * v2[i];
            }

            if (mag1 == 0 || mag2 == 0)
                return 0;

            return dot / (Math.Sqrt(mag1) * Math.Sqrt(mag2));
        }

        // Debug helper
        public int Count()
        {
            return _memory.Count;
        }
    }
}