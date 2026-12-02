using Microsoft.AspNetCore.Mvc;
using Monolegal.Facturas.Application;

namespace Monolegal.Facturas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FacturasController : ControllerBase
{
    private readonly ConsultaFacturas _consulta;

    public FacturasController(ConsultaFacturas consulta)
    {
        _consulta = consulta;
    }

    [HttpGet]
    public async Task<ActionResult<ResumenFacturas>> ObtenerResumen() =>
        Ok(await _consulta.ObtenerResumenAsync());
}