using System.Diagnostics;

namespace DevAgent.Monitoring
{
    public class PerformanceTracker
    {
        public IDisposable Track(string operation)
        {
            return new PerformanceScope(operation);
        }

        private class PerformanceScope : IDisposable
        {
            private readonly Stopwatch _timer;
            private readonly string _operation;

            public PerformanceScope(string operation)
            {
                _operation = operation;
                _timer = Stopwatch.StartNew();
            }

            public void Dispose()
            {
                _timer.Stop();
                Console.WriteLine($"[PERF] {_operation} took {_timer.ElapsedMilliseconds} ms");
            }
        }
    }
}