using System;
using System.Collections.Generic;

namespace StringCalculator.Domain
{
    public record ParsedInput(IEnumerable<string> Delimiters, ReadOnlyMemory<char> NumbersPart);

    public interface IInputParser
    {
        ParsedInput Parse(string input);
    }
}
