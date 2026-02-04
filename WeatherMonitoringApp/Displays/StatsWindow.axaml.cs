using Avalonia.Controls;

namespace WeatherMonitoringApp.Displays;

public partial class StatsWindow : Observer
{
    public StatsWindow()
    {
        InitializeComponent();
    }

    public override void Update(WeatherData data)
    {
        DisplayText.Text =
            $"(Stats)\nTemp avg: {data.Temperature}\nHumidity avg: {data.Humidity}";
    }
}
