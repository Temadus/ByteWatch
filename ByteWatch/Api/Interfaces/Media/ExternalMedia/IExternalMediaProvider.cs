using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Interfaces.Media.ExternalMedia;

public interface IExternalMediaProvider
{
    ExternalProvider ProviderName { get; }

    bool Supports(MediaType type);
    
    Task<List<ExternalMediaPreviewDto>> SearchAsync(string title, MediaType type);

    Task<ExternalMediaDto?> GetDetailsAsync(string ExternalId, MediaType type);
}