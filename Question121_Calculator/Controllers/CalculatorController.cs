using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Question121_Calculator.Models;
using Question121_Calculator.Serrvices;

namespace Question121_Calculator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculatorController : ControllerBase
    {
        private readonly ICalculatorService _calculatorService;
        private readonly ILogger<CalculatorController> _logger;

        public CalculatorController(
            ICalculatorService calculatorService,
            ILogger<CalculatorController> logger)
        {
            _calculatorService = calculatorService;
            _logger = logger;
        }

        [HttpPost("calculate")]
        public ActionResult<CalculationResponse> Calculate([FromBody] CalculationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Operation))
            {
                _logger.LogWarning("Operation cannot be empty");
                return BadRequest(new ErrorResponse
                {
                    StatusCode = 400,
                    Message = "Operation cannot be empty"
                });
            }

            var result = _calculatorService.Calculate(
                request.FirstNumber,
                request.SecondNumber,
                request.Operation
            );

            var response = new CalculationResponse
            {
                Result = result,
                Operation = request.Operation,
                Expression = $"{request.FirstNumber} {request.Operation} {request.SecondNumber} = {result}"
            };

            _logger.LogInformation("Calculation completed successfully: {Expression}", response.Expression);

            return Ok(response);
        }

        [HttpPost("add")]
        public ActionResult<CalculationResponse> Add([FromBody] CalculationRequest request)
        {
            var result = _calculatorService.Add(request.FirstNumber, request.SecondNumber);
            return Ok(CreateResponse(result, "+", request.FirstNumber, request.SecondNumber));
        }

        [HttpPost("subtract")]
        public ActionResult<CalculationResponse> Subtract([FromBody] CalculationRequest request)
        {
            var result = _calculatorService.Subtract(request.FirstNumber, request.SecondNumber);
            return Ok(CreateResponse(result, "-", request.FirstNumber, request.SecondNumber));
        }

        [HttpPost("multiply")]
        public ActionResult<CalculationResponse> Multiply([FromBody] CalculationRequest request)
        {
            var result = _calculatorService.Multiply(request.FirstNumber, request.SecondNumber);
            return Ok(CreateResponse(result, "*", request.FirstNumber, request.SecondNumber));
        }

        [HttpPost("divide")]
        public ActionResult<CalculationResponse> Divide([FromBody] CalculationRequest request)
        {
            var result = _calculatorService.Divide(request.FirstNumber, request.SecondNumber);
            return Ok(CreateResponse(result, "/", request.FirstNumber, request.SecondNumber));
        }

        private CalculationResponse CreateResponse(double result, string operation, double a, double b)
        {
            return new CalculationResponse
            {
                Result = result,
                Operation = operation,
                Expression = $"{a} {operation} {b} = {result}"
            };
        }
    }
}

