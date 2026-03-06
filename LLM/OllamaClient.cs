using System.Text;
using System.Text.Json;

namespace DevAgent.LLM
{
    public class OllamaClient
    {
        private readonly HttpClient _http = new HttpClient(); //  used to make HTTP calls to Ollama API

        public async Task<string> Ask(string prompt)   // Takes a question/prompt → returns AI's answer as string
        {
            var request = new {       // Build Request Anonymous Object
                model = "llama3",     // Which AI model Ollama should use
                prompt = prompt,      // The question you're asking AI
                stream = false        // get complete response at once, not word by word
            };

            var json = JsonSerializer.Serialize(request);    // Converts your C# object into a JSON string

            var response = await _http.PostAsync("http://localhost:11434/api/generate",
            new StringContent(json, Encoding.UTF8, "application/json"));    // Wraps JSON as HTTP request body

            var result = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(result);    // Parses raw JSON string into a navigable document

            return doc.RootElement.GetProperty("response").GetString();
        }
    }
}
