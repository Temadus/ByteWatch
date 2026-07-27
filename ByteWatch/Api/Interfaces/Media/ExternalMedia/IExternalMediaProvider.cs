using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Interfaces.Media.ExternalMedia;

public interface IExternalMediaProvider
{
    string ProviderName { get; }

    bool Supports(MediaType type);
    
    Task<List<ExternalMediaDto>> SearchAsync(string title, MediaType type);
}