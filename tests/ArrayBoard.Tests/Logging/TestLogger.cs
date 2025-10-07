using System;
using Xunit.Abstractions;

namespace ArrayBoard.Tests.Logging
{
    /// <summary>
    /// Simple console+xUnit output logger for test diagnostics.
    /// </summary>
    public sealed class TestLogger
    {
        private readonly ITestOutputHelper _output;

        public TestLogger(ITestOutputHelper output) => _output = output;

        public void Info(string message)
        {
            var line = $"[INFO] {DateTime.UtcNow:O} {message}";
            Console.WriteLine(line);
            _output.WriteLine(line);
        }

        public void Error(string message)
        {
            var line = $"[ERROR] {DateTime.UtcNow:O} {message}";
            Console.Error.WriteLine(line);
            _output.WriteLine(line);
        }
    }
}
