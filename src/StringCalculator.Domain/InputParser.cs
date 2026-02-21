using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace StringCalculator.Domain
{
    public class InputParser : IInputParser
    {
        private readonly IReasoningLogger _logger;

        public InputParser(IReasoningLogger logger)
        {
            _logger = logger;
        }

        public ParsedInput Parse(string input)
        {
            var delimiters = new List<string> { ",", "\n" };
            var inputMemory = input.AsMemory();

            var headerMatch = Regex.Match(input, @"^//(.+?)(?:\n|//)");

            if (headerMatch.Success)
            {
                var headerContent = headerMatch.Groups[1].Value;
                // Calcoliamo l'offset iniziale per la parte numerica
                var offset = headerMatch.Length;
                var numbersPart = inputMemory.Slice(offset);

                var customDelims = Regex.Matches(headerContent, @"\[(.*?)\]")
                                        .Cast<Match>()
                                        .Select(m => m.Groups[1].Value)
                                        .ToList();

                if (customDelims.Any())
                {
                    delimiters.AddRange(customDelims);
                    _logger.LogStep("PARSER", $"Detected multi-delimiters: {string.Join(", ", customDelims)}");
                }
                else
                {
                    delimiters.Add(headerContent);
                    _logger.LogStep("PARSER", $"Detected single delimiter: {headerContent}");
                }

                return new ParsedInput(delimiters, numbersPart);
            }

            return new ParsedInput(delimiters, inputMemory);
        }
    }
}
