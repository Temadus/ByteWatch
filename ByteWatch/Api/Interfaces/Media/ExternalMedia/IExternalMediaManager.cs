using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Interfaces.Media.ExternalMedia;

public interface IExternalManager
{
    Task<List<ExternalMediaDto>> SearchAsync(string title, MediaType type);
}