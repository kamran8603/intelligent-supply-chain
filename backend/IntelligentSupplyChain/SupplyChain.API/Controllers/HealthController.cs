using Microsoft.AspNetCore.Mvc;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IHealthService _healthService;
    public HealthController(IHealthService healthService)
    {
        _healthService = healthService;
    }
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            message=_healthService.GetStatus(),
            version="1.0.1"
        });
    }
    
}