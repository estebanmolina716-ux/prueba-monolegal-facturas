using Monolegal.Facturas.Application;

namespace Monolegal.Facturas.Api;

public record EstadoEjecucion(bool EnProceso, ResultadoProceso? UltimoResultado);

// Ejecuta el proceso en segundo plano para que la API responda de inmediato.
public class EjecutorRecordatorios
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<EjecutorRecordatorios> _logger;
    private int _enProceso;

    public EjecutorRecordatorios(IServiceScopeFactory scopes, ILogger<EjecutorRecordatorios> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    public bool EnProceso => Volatile.Read(ref _enProceso) == 1;
    public ResultadoProceso? UltimoResultado { get; private set; }

    public bool Iniciar()
    {
        if (Interlocked.CompareExchange(ref _enProceso, 1, 0) == 1) return false;

        UltimoResultado = null;
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var procesador = scope.ServiceProvider.GetRequiredService<ProcesadorRecordatorios>();
                UltimoResultado = await procesador.ProcesarAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar los recordatorios");
                UltimoResultado = new ResultadoProceso(0, 0, new[] { $"Error general: {ex.Message}" });
            }
            finally
            {
                Interlocked.Exchange(ref _enProceso, 0);
            }
        });
        return true;
    }
}