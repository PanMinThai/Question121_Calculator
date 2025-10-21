namespace Question121_Calculator.Models
{
    public class CalculationResponse
    {
        public double Result { get; set; }
        public string Operation { get; set; } = string.Empty;
        public string Expression { get; set; } = string.Empty;
    }
}
