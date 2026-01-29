using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace WebApplication_TelemetryPDApi
{
    public interface IPredictiveDiagnosticService
    {
        string RetrievePredictiveDiagnostics(string clientId);
        void AddTelemetryData(TelemetryData telemetryData);
    }

    public class PredictiveDiagnosticService : IPredictiveDiagnosticService
    {
        private readonly ILogger<PredictiveDiagnosticService> _logger;

        private static readonly ConcurrentDictionary<string, ConcurrentQueue<TelemetryData>> _telemetryStore
            = new();

        public PredictiveDiagnosticService(ILogger<PredictiveDiagnosticService> logger)
        {
            _logger = logger;
        }

        public void AddTelemetryData(TelemetryData telemetryData)
        {
            if (telemetryData == null)
                throw new ArgumentNullException(nameof(telemetryData));

            if (string.IsNullOrWhiteSpace(telemetryData.ClientId))
                throw new ArgumentException("ClientId is required.");

            var queue = _telemetryStore.GetOrAdd(
                telemetryData.ClientId,
                _ => new ConcurrentQueue<TelemetryData>()
            );

            queue.Enqueue(telemetryData);

            _logger.LogInformation(
                "Telemetry added for ClientId {ClientId} at {Timestamp}",
                telemetryData.ClientId,
                telemetryData.Timestamp
            );
        }

        public string RetrievePredictiveDiagnostics(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                throw new ArgumentException("ClientId is required.");

            if (!_telemetryStore.TryGetValue(clientId, out var queue) || queue.IsEmpty)
            {
                _logger.LogWarning("No telemetry found for ClientId {ClientId}", clientId);
                return "No telemetry data available.";
            }

            var latest = queue.Last();

            var diagnosis = Evaluate(latest);

            if (diagnosis != "Normal")
            {
                _logger.LogWarning(
                    "Non-normal diagnostic for ClientId {ClientId}: {Diagnosis}",
                    clientId,
                    diagnosis
                );
            }

            return diagnosis;
        }

        private static string Evaluate(TelemetryData telemetry)
        {
            if (telemetry.CpuUsage > 85 || telemetry.MemoryUsage > 90)
                return "High Resource Usage.";

            if (telemetry.DiskErros > 5)
                return "Disk Issues Detected.";

            if (telemetry.NetworkLatency > 200)
                return "Network Latency High.";

            return "Normal";
        }
    }
}
