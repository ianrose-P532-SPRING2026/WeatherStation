using Avalonia.Controls;

namespace WeatherMonitoringApp.Displays;

public partial class StatsWindow : Window
{
    public StatsWindow()
    {
        InitializeComponent();
    }

    public void Update(WeatherData data)
    {
        DisplayText.Text =
            $"(Stats)\nTemp avg: {data.Temperature}\nHumidity avg: {data.Humidity}";
    }
}
