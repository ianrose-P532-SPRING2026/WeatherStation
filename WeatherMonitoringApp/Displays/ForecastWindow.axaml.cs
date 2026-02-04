using Avalonia.Controls;

namespace WeatherMonitoringApp.Displays;

public partial class ForecastWindow : Window
{
    public ForecastWindow()
    {
        InitializeComponent();
    }

    public void Update(WeatherData data)
    {
        DisplayText.Text =
            $"(Forecast)\nBased on pressure: {data.Pressure}";
    }
}
