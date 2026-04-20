using Microsoft.AspNetCore.Mvc;
using MyApi.Services;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController : ControllerBase
{
    private readonly ITestService _testService;

    public TestsController(ITestService testService)
    {
        _testService = testService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_testService.GetAll());
    }
    
    [HttpPost]
    public IActionResult Post([FromBody] Test test)
    {
        _testService.Create(test);
        return Ok(new { success = true, message = "Test created" });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _testService.Delete(id);
        if (!deleted)
        {
            return NotFound();
        }

        return Ok(new { success = true, message = "Test deleted" });
    }
}