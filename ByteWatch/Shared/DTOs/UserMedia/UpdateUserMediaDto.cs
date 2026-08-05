using ByteWatch.Shared.DTOs.Progress;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.DTOs.UserMedia;

public class UpdateUserMediaDto
{
    public WatchStatus? Status { get; set; }
    public double? UserRating { get; set; }
    public ProgressDto? Progress { get; set; }
}