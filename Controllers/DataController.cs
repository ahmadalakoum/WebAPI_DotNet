using Microsoft.AspNetCore.Mvc;
using task2.Services;


namespace task2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataController : ControllerBase
{

    private readonly IDataService _service;


    public DataController(IDataService service)
    {
        _service = service;
    }



    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _service.GetAllAsync();
        return Ok(data);

    }

    [HttpGet("calculate")]
    public IActionResult Calculate()
    {
        Task<int> calculationTask = Task.Run(() =>
        {
            Random random = new Random();

            int number1 = random.Next(1, 100);
            int number2 = random.Next(1, 100);

            // Simulate some work
            Thread.Sleep(2000);

            return number1 + number2;
        });

        var continuation = calculationTask.ContinueWith(task =>
        {
            return new
            {
                Message = "Calculation completed successfully",
                Result = task.Result,
                CompletedAt = DateTime.Now
            };
        });

        return Ok(continuation.Result);
    }


}