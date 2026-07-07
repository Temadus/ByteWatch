using ByteWatch.App.Models;

namespace ByteWatch.App.Data;

public class SampleMediaDataSource : IMediaDataSource
{
    private readonly List<MediaItem> _mediaItems = new()
    {
        new MediaItem
        {
            Title = "Interstellar",
            Type = MediaItem.MediaType.Movie,
            Year = "2014",
            Subtitle = "Christopher Nolan",
            Progress = 0.65,
            ProgressText = "65%",
            RatingText = "★ 8.8",
            PosterUrl = "https://thfvnext.bing.com/th/id/R.ba26a3fc831a0bb87736889e02172657?rik=uXyAdlOkXmrwnw&pid=ImgRaw&r=0"
        },
        new MediaItem
        {
            Title = "Dark",
            Type = MediaItem.MediaType.Series,
            Year = "2017",
            Subtitle = "Netflix",
            Progress = 0.30,
            ProgressText = "30%",
            RatingText = "★ 9.0",
            PosterUrl = "https://tse3.mm.bing.net/th/id/OIP.GS0qYyo66L9WQZJEHjP19wHaK_?cb=thfvnextfalcon4&rs=1&pid=ImgDetMain&o=7&rm=3"
        },
        new MediaItem
        {
            Title = "Breaking Bad",
            Type = MediaItem.MediaType.Series,
            Year = "2008",
            Subtitle = "AMC",
            Progress = 1.00,
            ProgressText = "100%",
            RatingText = "★ 9.5",
            PosterUrl = "https://www.bing.com/images/search?view=detailV2&ccid=%2fX%2bw7Hk7&id=ED844187D392F5543C1A0D23D01703BC78271E78&thid=OIP._X-w7Hk78FcVhM2zV96RLgHaId&mediaurl=https%3a%2f%2fi.redd.it%2f4j02vdbcupha1.jpg&cdnurl=https%3a%2f%2fthfvnext.bing.com%2fth%2fid%2fR.fd7fb0ec793bf0571584cdb357de912e%3frik%3deB4neLwDF9AjDQ%26pid%3dImgRaw%26r%3d0&exph=2400&expw=2100&q=Breaking+Bad+Poster&FORM=IRPRST&ck=917B337A614DBD43645E2804F9B0F352&selectedIndex=3&itb=0&ajaxhist=0&ajaxserp=0"
        },
        new MediaItem
        {
            Title = "The Dark Knight",
            Type = MediaItem.MediaType.Movie,
            Year = "2008",
            Subtitle = "Christopher Nolan",
            Progress = 0.90,
            ProgressText = "90%",
            RatingText = "★ 9.0",
            PosterUrl = "https://wallpapercave.com/wp/PQzCndX.jpg"
        },
        new MediaItem
        {
            Title = "Inception",
            Type = MediaItem.MediaType.Movie,
            Year = "2010",
            Subtitle = "Christopher Nolan",
            Progress = 0.15,
            ProgressText = "15%",
            RatingText = "★ 8.8",
            PosterUrl = "https://2.bp.blogspot.com/-xFYEth1IzNg/T7aRDDExXfI/AAAAAAAABxs/UUKfDL0Tgw0/s1600/inception-poster.jpg"
        },
        new MediaItem
        {
            Title = "Arcane",
            Type = MediaItem.MediaType.Series,
            Year = "2021",
            Subtitle = "Netflix",
            Progress = 0.55,
            ProgressText = "55%",
            RatingText = "★ 9.0",
            PosterUrl = "https://m.media-amazon.com/images/M/MV5BOWJhYjdjNWEtMWFmNC00ZjNkLThlZGEtN2NkM2U3NTVmMjZkXkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg"
        },
        new MediaItem
        {
            Title = "The Witcher",
            Type = MediaItem.MediaType.Series,
            Year = "2019",
            Subtitle = "Netflix",
            Progress = 0.10,
            ProgressText = "10%",
            RatingText = "★ 8.1",
            PosterUrl = "https://m.media-amazon.com/images/M/MV5BMTQ5MDU5MTktMDZkMy00NDU1LWIxM2UtODg5OGFiNmRhNDBjXkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg"
        },
        new MediaItem
        {
            Title = "Oppenheimer",
            Type = MediaItem.MediaType.Movie,
            Year = "2023",
            Subtitle = "Christopher Nolan",
            Progress = 0.00,
            ProgressText = "0%",
            RatingText = "★ 8.5"
        },
        new MediaItem
        {
            Title = "Dune",
            Type = MediaItem.MediaType.Movie,
            Year = "2021",
            Subtitle = "Denis Villeneuve",
            Progress = 0.45,
            ProgressText = "45%",
            RatingText = "★ 8.3"
        },
        new MediaItem
        {
            Title = "Stranger Things",
            Type = MediaItem.MediaType.Series,
            Year = "2016",
            Subtitle = "Netflix",
            Progress = 0.80,
            ProgressText = "80%",
            RatingText = "★ 8.7"
        },
        new MediaItem
        {
            Title = "The Lord of the Rings",
            Type = MediaItem.MediaType.Movie,
            Year = "2001",
            Subtitle = "Peter Jackson",
            Progress = 1.00,
            ProgressText = "100%",
            RatingText = "★ 8.9"
        },
        new MediaItem
        {
            Title = "Sherlock",
            Type = MediaItem.MediaType.Series,
            Year = "2010",
            Subtitle = "BBC",
            Progress = 0.25,
            ProgressText = "25%",
            RatingText = "★ 9.1"
        },
    };

    public List<MediaItem> GetAllMedia()
    {
        return _mediaItems;
    }
}