using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Models.Progress;

public class ProgressUpdateData
{
    public WatchStatus Status { get; set; }
    public double Current { get; set; }
}