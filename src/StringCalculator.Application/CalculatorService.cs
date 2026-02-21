using System;
using System.Linq;
using StringCalculator.Domain;

namespace StringCalculator.Application
{
    public class CalculatorService : ICalculatorService
    {
        private readonly IStringCalculator _calculator;
        private readonly IReasoningLogger _logger;

        public CalculatorService(IStringCalculator calculator, IReasoningLogger logger)
        {
            _calculator = calculator;
            _logger = logger;
        }

        public CalculationResponse Calculate(string input)
        {
            var response = new CalculationResponse();

            try
            {
                response.Result = _calculator.Add(input);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = ex.Message;
                _logger.LogError(ex.Message);
            }
            finally
            {
                response.ReasoningLogs = _logger.GetLogs().ToList();
            }

            return response;
        }
    }
}
