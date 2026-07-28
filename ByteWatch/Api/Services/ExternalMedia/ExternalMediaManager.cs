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

    public async Task<List<ExternalMediaPreviewDto>> SearchAsync(string title, MediaType type)
    {
        var results = new List<ExternalMediaPreviewDto>();

        var supportedProviders = _providers
            .Where(x => x.Supports(type))
            .ToList();

        foreach (var provider in supportedProviders)
        {
            try
            {
                var providerResults = await provider.SearchAsync(title, type);

                if (providerResults is not null)
                {
                    results.AddRange(providerResults);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{provider.ProviderName} failed: {ex.Message}");
            }
        }

        return results;
    }

    public async Task<ExternalMediaDto?> GetDetailsAsync(ExternalProvider providerType, string externalId, MediaType type)
    {
        var provider = _providers.FirstOrDefault(p => p.ProviderName == providerType);

        if (provider == null)
            return null;

        try
        {
            return await provider.GetDetailsAsync(externalId, type);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{provider.ProviderName} failed: {ex.Message}");
            return null;
        }
    }
}