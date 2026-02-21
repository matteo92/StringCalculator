using System;
using System.Collections.Generic;

namespace StringCalculator.Domain
{
    public record LogEntry(string Step, string Details);

    public interface IReasoningLogger
    {
        void LogStep(string step, string details);
        void LogError(string error);
        IEnumerable<LogEntry> GetLogs();
        void Clear();
    }

    public class ReasoningLogger : IReasoningLogger
    {
        private readonly List<LogEntry> _logs = new();

        public void LogStep(string step, string details)
        {
            _logs.Add(new LogEntry(step, details));
        }

        public void LogError(string error)
        {
            _logs.Add(new LogEntry("ERROR", error));
        }

        public IEnumerable<LogEntry> GetLogs()
        {
            return _logs;
        }

        public void Clear()
        {
            _logs.Clear();
        }
    }
}
