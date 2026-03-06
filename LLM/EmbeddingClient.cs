using System.Text;
using System.Text.Json;

namespace DevAgent.LLM
{
    public class EmbeddingClient
    {
        private readonly HttpClient _http = new();

        // Embedding will Convert Input Text into similar Float numbers
        public async Task<float[]> CreateEmbedding(string text)
        {
            var payload = new {      // Creates an Anonymous Object
                model = "nomic-embed-text",     //  is the embedding model running locally via Ollama (an open-source local LLM runner).
                prompt = text
            };

            var json = JsonSerializer.Serialize(payload);

            var response = await _http.PostAsync(      // Calling the Local Ollama API
                "http://localhost:11434/api/embeddings",
                new StringContent(json, Encoding.UTF8, "application/json")  // wraps the JSON with the correct Content-Type: application/json header.
                );

            var result = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(result);

            return doc.RootElement.GetProperty("embedding")
                .EnumerateArray()
                .Select(x => x.GetSingle())
                .ToArray();

            // the return type will be something like : {
            // "embedding": [0.12, -0.45, 0.87, 0.33, ...]
            // }
        }

        /* Now this system will convert any piece of text into meaning Vector */
    }
}
