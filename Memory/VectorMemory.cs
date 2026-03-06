namespace DevAgent.Memory
{
    public class VectorMemory
    {
        /* for each file
           read file
           split into chunks
           embed chunk
           store vector
         */

        private readonly List<(string Text, float[] Vector)> _memory = new();

        public void Store(string text, float[] vector)
        {
            _memory.Add((text, vector));
        }

        public string Search(float[] queryVector)
        {
            double bestScore = double.MinValue;
            string bestText = "";

            foreach (var item in _memory)
            {
                var score = CosineSimilarity(queryVector, item.Vector);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestText = item.Text;  // related text based on cosine similarity score
                }
            }

            return bestText;
        }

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

            return dot / (Math.Sqrt(mag1) * Math.Sqrt(mag2));
        }
    }
}
