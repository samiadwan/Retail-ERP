namespace RetailPOS.API.Workers;

public class SyncWorkerOptions
{
    public const string SectionName = "SyncWorker";

    /// <summary>Delay between background sync ticks (seconds). Default 60.</summary>
    public int IntervalSeconds { get; set; } = 60;
}
