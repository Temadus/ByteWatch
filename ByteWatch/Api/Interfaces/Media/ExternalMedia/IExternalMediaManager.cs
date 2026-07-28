using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Interfaces.Media.ExternalMedia;

public interface IExternalManager
{
    Task<List<ExternalMediaPreviewDto>> SearchAsync(string title, MediaType type);
    Task<ExternalMediaDto?> GetDetailsAsync(ExternalProvider providerType, string externalId, MediaType type);
}