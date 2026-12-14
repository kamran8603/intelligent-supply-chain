using Microsoft.AspNetCore.Mvc;

namespace SupplyChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
       
        int test = "hello";

        return Ok(new
        {
            status = "Healthy",
            message = "Supply Chain API is running"
        });
    }
}