using System.Diagnostics;

namespace DevAgent.Monitoring
{
    public class PerformanceTracker
    {
        private readonly Stopwatch _timer = new();

        public void Start()
        {
            _timer.Restart();
        }

        public void Stop(string operation)
        {
            _timer.Stop();
            Console.WriteLine($"[PERF] {operation} took {_timer.ElapsedMilliseconds} ms");
        }
    }
}
