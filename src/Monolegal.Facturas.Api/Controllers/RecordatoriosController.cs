using Microsoft.AspNetCore.Mvc;
using Monolegal.Facturas.Application;

namespace Monolegal.Facturas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecordatoriosController : ControllerBase
{
    private readonly ProcesadorRecordatorios _procesador;

    public RecordatoriosController(ProcesadorRecordatorios procesador)
    {
        _procesador = procesador;
    }

    [HttpPost("procesar")]
    public async Task<ActionResult<ResultadoProceso>> Procesar() =>
        Ok(await _procesador.ProcesarAsync());
}