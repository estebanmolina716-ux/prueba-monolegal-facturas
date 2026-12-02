using Microsoft.AspNetCore.Mvc;

namespace Monolegal.Facturas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecordatoriosController : ControllerBase
{
    private readonly EjecutorRecordatorios _ejecutor;

    public RecordatoriosController(EjecutorRecordatorios ejecutor)
    {
        _ejecutor = ejecutor;
    }

    [HttpPost("procesar")]
    public IActionResult Procesar() =>
        _ejecutor.Iniciar()
            ? Accepted(new EstadoEjecucion(true, null))
            : Conflict(new { mensaje = "Ya hay un proceso de recordatorios en ejecución." });

    [HttpGet("estado")]
    public ActionResult<EstadoEjecucion> Estado() =>
        Ok(new EstadoEjecucion(_ejecutor.EnProceso, _ejecutor.UltimoResultado));
}