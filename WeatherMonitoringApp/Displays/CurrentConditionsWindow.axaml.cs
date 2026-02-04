using Avalonia.Controls;

namespace WeatherMonitoringApp.Displays;

public partial class CurrentConditionsWindow : Window
{
    public CurrentConditionsWindow()
    {
        InitializeComponent();
    }

    public void Update(WeatherData data)
    {
        DisplayText.Text =
            $"Temp: {data.Temperature}\n" +
            $"Humidity: {data.Humidity}\n" +
            $"Pressure: {data.Pressure}";
    }
}
