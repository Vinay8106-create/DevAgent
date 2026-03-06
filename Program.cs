using DevAgent.Agent;
using DevAgent.LLM;
using DevAgent.Monitoring;
using DevAgent.Tools;

class Program
{
    static async Task Main(string[] args)
    {
        var fileSystemTools = new FileSystemTools();
        var ollamaClient = new OllamaClient();

        var performanceTracker = new PerformanceTracker();

        var agentTools = new AgentTools(fileSystemTools);

        var Agent = new Agent(fileSystemTools, ollamaClient, agentTools, performanceTracker);
        await Agent.Run();
    }
}