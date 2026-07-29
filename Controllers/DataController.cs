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
    public IActionResult Get()
    {
        var data = _service.GetAll();
        return Ok(data);

    }

}