namespace WebApplication_TelemetryPDApi
{
    public class TelemetryData
    {
        public string ClientId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public float CpuUsage { get; set; }
        public float MemoryUsage { get; set; }
        public int DiskErros { get; set; }
        public int NetworkLatency { get; set; }
    }
}
