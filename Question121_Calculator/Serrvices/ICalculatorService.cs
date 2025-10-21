namespace Question121_Calculator.Serrvices
{
    public interface ICalculatorService
    {
        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
        double Calculate(double a, double b, string operation);
    }
}
