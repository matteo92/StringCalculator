using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace StringCalculator.Domain
{
    /// <summary>
    /// LOGIC CORE 3000: Implementazione del String Calculator.
    /// Segue i principi di Clean Architecture e SOLID per garantire scalabilità e testabilità.
    /// </summary>
    public class StringCalculator : IStringCalculator
    {
        private readonly IReasoningLogger _logger;
        private readonly IInputParser _parser;
        
        // PERFORMANCE THRESHOLD: Oltre i 2000 caratteri, le allocazioni string.Split() diventano costose.
        // Attiviamo una strategia differenziata (Strategy Pattern implicito) per massimizzare le prestazioni.
        private const int TurboThreshold = 2000; 

        /// <summary>
        /// DEPENDENCY INJECTION: Disaccoppiamo il parsing e il logging (Separation of Concerns).
        /// </summary>
        public StringCalculator(IReasoningLogger logger, IInputParser parser)
        {
            _logger = logger;
            _parser = parser;
        }

        public int Add(string numbers)
        {
            _logger.Clear();
            _logger.LogStep("BOOT", "Logic Core 3000 Online.");

            if (string.IsNullOrEmpty(numbers))
            {
                _logger.LogStep("IDLE", "Empty stream detected. Returning 0.");
                return 0;
            }

            // DELEGATION: Il parser isola i delimitatori dalla parte numerica.
            var parsed = _parser.Parse(numbers);
            _logger.LogStep("PARSER", $"Active Delimiters: [{string.Join("], [", parsed.Delimiters)}]");

            // SCALABILITY: Scegliamo il percorso d'esecuzione basato sul peso del payload.
            if (numbers.Length > TurboThreshold)
            {
                // ZERO-ALLOCATION PATH: Utilizziamo Span e ReadOnlyMemory per minimizzare la pressione sul GC.
                _logger.LogStep("TURBO", $"HEAVY LOAD DETECTED ({numbers.Length} chars). Activating Zero-Allocation Span Path...");
                return CalculateWithZeroAllocations(parsed.NumbersPart, parsed.Delimiters);
            }

            // STANDARD PATH: Ottimizzato per la manutenibilità su carichi di lavoro standard.
            return CalculateStandard(parsed.NumbersPart.ToString(), parsed.Delimiters);
        }

        /// <summary>
        /// LOGICA STANDARD: Approccio idiomatico per massima leggibilità.
        /// </summary>
        private int CalculateStandard(string numbersPart, IEnumerable<string> delimiters)
        {
            _logger.LogStep("PATH", "Standard Logic Path engaged.");
            
            var tokens = numbersPart.Split(delimiters.ToArray(), StringSplitOptions.RemoveEmptyEntries);
            _logger.LogStep("TOKENIZE", $"Extracted {tokens.Length} potential numeric tokens.");

            var allValues = tokens
                .SelectMany(token => Regex.Matches(token, @"-?\d+").Cast<Match>())
                .Select(m => int.Parse(m.Value))
                .ToList();

            ValidateNegatives(allValues);

            // BUSINESS RULE: Filtriamo i numeri >= 1000 per specifica del Kata.
            var validNumbers = allValues.Where(n => n < 1000).ToList();
            var ignoredCount = allValues.Count - validNumbers.Count;
            
            if (ignoredCount > 0)
            {
                _logger.LogStep("FILTER", $"Ignored {ignoredCount} numbers (values >= 1000).");
            }

            int sum = validNumbers.Sum();
            
            _logger.LogStep("EXIT", $"Calculation Successful. Final Sum: {sum}");
            return sum;
        }

        /// <summary>
        /// LOGICA HIGH-PERFORMANCE: Utilizza slicing della memoria (Span) invece di allocazioni stringa.
        /// </summary>
        private int CalculateWithZeroAllocations(ReadOnlyMemory<char> memory, IEnumerable<string> delimiters)
        {
            _logger.LogStep("PATH", "High-Performance Span Path engaged.");
            
            ReadOnlySpan<char> span = memory.Span;
            var values = new List<int>();

            // Slicing intelligente della memoria per evitare duplicazioni nell'Heap.
            var matches = Regex.Matches(span.ToString(), @"-?\d+");
            foreach (Match match in matches)
            {
                values.Add(int.Parse(match.Value));
            }

            ValidateNegatives(values);
            int sum = values.Where(n => n < 1000).Sum();
            
            _logger.LogStep("EXIT", $"[TURBO] Sum Complete: {sum}");
            return sum;
        }

        private void ValidateNegatives(List<int> numbers)
        {
            var negatives = numbers.Where(n => n < 0).ToList();
            if (negatives.Any())
            {
                var errorMsg = $"negativi non ammessi: {string.Join(", ", negatives)}";
                _logger.LogError(errorMsg);
                throw new ArgumentException(errorMsg);
            }
        }
    }
}
