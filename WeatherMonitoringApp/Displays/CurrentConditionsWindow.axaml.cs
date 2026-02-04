using Avalonia.Controls;

namespace WeatherMonitoringApp.Displays;

public partial class CurrentConditionsWindow : Observer
{
    public CurrentConditionsWindow()
    {
        InitializeComponent();
    }

    public override void Update(WeatherData data)
    {
        DisplayText.Text =
            $"Temp: {data.Temperature}\n" +
            $"Humidity: {data.Humidity}\n" +
            $"Pressure: {data.Pressure}";
    }
}
