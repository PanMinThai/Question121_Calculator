namespace Question121_Calculator.Serrvices
{
    public class CalculatorService : ICalculatorService
    {
        private readonly ILogger<CalculatorService> _logger;

        public CalculatorService(ILogger<CalculatorService> logger)
        {
            _logger = logger;
        }

        public double Add(double a, double b)
        {
            _logger.LogInformation("Performing addition: {A} + {B}", a, b);
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            _logger.LogInformation("Performing subtraction: {A} - {B}", a, b);
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            _logger.LogInformation("Performing multiplication: {A} * {B}", a, b);
            return a * b;
        }

        public double Divide(double a, double b)
        {
            _logger.LogInformation("Performing division: {A} / {B}", a, b);

            if (b == 0)
            {
                _logger.LogError("Division by zero attempted");
                throw new DivideByZeroException("Cannot divide by zero");
            }

            return a / b;
        }

        public double Calculate(double a, double b, string operation)
        {
            return operation.ToLower() switch
            {
                "add" or "+" => Add(a, b),
                "subtract" or "-" => Subtract(a, b),
                "multiply" or "*" => Multiply(a, b),
                "divide" or "/" => Divide(a, b),
                _ => throw new ArgumentException($"Invalid operation: {operation}")
            };
        }
    }
}
