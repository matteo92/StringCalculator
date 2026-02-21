using System.Collections.Generic;
using StringCalculator.Domain;

namespace StringCalculator.Application
{
    public class CalculationResponse
    {
        public int Result { get; set; }
        public List<LogEntry> ReasoningLogs { get; set; } = new();
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public interface ICalculatorService
    {
        CalculationResponse Calculate(string input);
    }
}
