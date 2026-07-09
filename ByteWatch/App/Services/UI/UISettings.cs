namespace ByteWatch.App.Services.UI;

public class UISettings
{
    public double MediaCardWitdh { get; set; }

    public double MediaCardHeight =>
        MediaCardWitdh * 1.75;

    public double MediaCardPosterHeight =>
        MediaCardWitdh * 0.75;

    public double MediaCardTitleFontSize { get; set; }
    public double MediaCardMetaFontSize { get; set; }
    public double MediaCardSpacing { get; set; }

    public double DetailPosterHeight { get; set; }

    public void ConfigureForDevice()
    {
        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
        {
            MediaCardWitdh = 90;
            MediaCardTitleFontSize = 10;
            MediaCardMetaFontSize = 8;
            MediaCardSpacing = 5;

            DetailPosterHeight=200;
        }
        else if (DeviceInfo.Idiom == DeviceIdiom.Tablet)
        {
            MediaCardWitdh = 120;
            MediaCardTitleFontSize = 14;
            MediaCardMetaFontSize = 10;
            MediaCardSpacing = 10;

            DetailPosterHeight=200;
        }
        else
        {
            MediaCardWitdh = 140;
            MediaCardTitleFontSize = 14;
            MediaCardMetaFontSize = 10;
            MediaCardSpacing = 12;

            DetailPosterHeight=300;
        }
    }
}