using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.Rules;

public static class MediaTypeRules
{
    public static bool IsValidSubType(MediaType type, MediaSubType subType)
    {
        if (subType == MediaSubType.None)
            return true;
        
        return type switch
        {
            MediaType.Movie =>
                subType == MediaSubType.Anime,

            MediaType.Series =>
                subType == MediaSubType.Anime,

            MediaType.Book =>
                subType == MediaSubType.Manga ||
                subType == MediaSubType.Comic,

            _ => false
        };
    }
}