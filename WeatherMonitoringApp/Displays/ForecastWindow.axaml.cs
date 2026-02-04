using Avalonia.Controls;

namespace WeatherMonitoringApp.Displays;

public partial class ForecastWindow : Observer
{
    public ForecastWindow()
    {
        InitializeComponent();
    }

    public override void Update(WeatherData data)
    {
        DisplayText.Text =
            $"(Forecast)\nBased on pressure: {data.Pressure}";
    }
}
