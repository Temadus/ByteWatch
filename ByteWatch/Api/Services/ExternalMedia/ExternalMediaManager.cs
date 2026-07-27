using ByteWatch.Api.Interfaces.Media.ExternalMedia;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Services.ExternalMedia;

public class ExternalMediaManager : IExternalManager
{
    private readonly IEnumerable<IExternalMediaProvider> _providers;

    public ExternalMediaManager(IEnumerable<IExternalMediaProvider> providers)
    {
        _providers = providers;
    }

    public async Task<List<ExternalMediaDto>> SearchAsync(string title, MediaType type)
    {
        var results = new List<ExternalMediaDto>();

        var supportedProviders = _providers
            .Where(x => x.Supports(type));

        foreach (var provider in supportedProviders)
        {
            var providerResults = await provider.SearchAsync(title, type);

            if (providerResults is not null)
            {
                results.AddRange(providerResults);
            }
        }

        return results;
    }
}