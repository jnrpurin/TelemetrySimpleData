
namespace WebApplication_TelemetryPDApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddTransient<IPredictiveDiagnosticService, PredictiveDiagnosticService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapPost("/AddTelemetryData", (TelemetryData data, IPredictiveDiagnosticService service, ILogger<Program> logger) =>
            {
                try
                {
                    service.AddTelemetryData(data);
                    return Results.Ok();
                }
                catch (ArgumentException ex)
                {
                    logger.LogWarning(ex, "Invalid telemetry data.");
                    return Results.BadRequest(ex.Message);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Unexpected error while adding telemetry.");
                    return Results.Problem("Unexpected error.");
                }
            });

            app.MapGet("/GetTelemetryData/{clientId}/Diagnostic", (string clientId, IPredictiveDiagnosticService service, ILogger<Program> logger) =>
            {
                try
                {
                    var telemetryLatest = service.RetrievePredictiveDiagnostics(clientId);
                    return Results.Ok(telemetryLatest);
                }
                catch (ArgumentException ex)
                {
                    logger.LogWarning(ex, "Invalid ClientId.");
                    return Results.BadRequest(ex.Message);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error retrieving diagnostic.");
                    return Results.Problem("Could not retrieve diagnostic.");
                }
            });

            app.Run();
        }
    }
}
