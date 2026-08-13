using Microsoft.AspNetCore.Mvc;

namespace SistemaTurnos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TurnosController : ControllerBase
{
    [HttpGet]
    public IActionResult Saludar()
    {
        return Ok(new { mensaje = "Bienvenido al sistema de tunros."});
    }
}
