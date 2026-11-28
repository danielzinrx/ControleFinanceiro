using Microsoft.Extensions.Diagnostics.HealthChecks;
using ControleFinanceiro.Infrastructure.Data;

namespace ControleFinanceiro.Api.Health;

/// <summary>
/// Verifica se a API consegue se conectar ao banco de dados configurado.
/// </summary>
public class DatabaseHealthCheck(AppDbContext db, ILogger<DatabaseHealthCheck> logger) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await db.Database.CanConnectAsync(cancellationToken);
            if (canConnect)
            {
                return HealthCheckResult.Healthy("Conexão com o banco de dados operacional.");
            }

            logger.LogWarning("Health check falhou: banco de dados inacessível.");
            return HealthCheckResult.Unhealthy("Não foi possível conectar ao banco de dados.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao verificar saúde do banco de dados.");
            return HealthCheckResult.Unhealthy("Erro ao consultar o banco de dados.", ex);
        }
    }
}
