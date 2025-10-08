using MudBlazor;

namespace Xota.Radio.Helpers;

public static class ViewHelpers
{
    public static bool IsX(string source, string compare){
        if (source.Contains(compare))
            return true;

        return false;
    }

    public static string FormatFrequency(string frequency)
    {
        if (string.IsNullOrWhiteSpace(frequency))
            return "Unknown";
        
        decimal freq;

        if (!Decimal.TryParse(frequency, out freq))
            return "Unknown";

        return (freq/1000).ToString() + " MHz";
    }

    public static string ConvertBand(int band)
    {
        if (band < 100)
            return band.ToString() + " cm";

        var bandMeters = band / 100;

        return bandMeters + " m";

    }

    public static string GetXColor(string type)
    {
        var color = Colors.BlueGray.Darken3;

        switch (type)
        {
            case "SOTA":
                color = Colors.Red.Darken3;
                break;
            case "POTA":
                color = Colors.Green.Darken3;
                break;
            case "RaDAR":
                color = Colors.Purple.Darken3;
                break;
            default:
                color = Colors.BlueGray.Darken3;
                break;
        }

        return color;
    }
}
