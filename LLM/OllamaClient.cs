using System.Text;
using System.Text.Json;

namespace DevAgent.LLM
{
    public class OllamaClient
    {
        private readonly HttpClient _http;    // used to make HTTP calls to Ollama API

        public OllamaClient()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:11434")
            };
        }

        public async Task<string> Ask(string prompt)        // Takes a question/prompt → returns AI's answer as string
        {
            var request = new {      // Build Request Anonymous Object
                model = "llama3",    // Which AI model Ollama should use
                prompt = prompt,     // The question you're asking AI
                stream = false,      // get complete response at once, not word by word
                options = new {
                    temperature = 0.2
                }
            };

            var json = JsonSerializer.Serialize(request);     // Converts your C# object into a JSON string

            var response = await _http.PostAsync(
                "/api/generate",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Ollama error: " + result);
            }

            using var doc = JsonDocument.Parse(result);

            return doc.RootElement.GetProperty("response").GetString() ?? "";
        }
    }
}
