using Avalonia.Controls;

namespace WeatherMonitoringApp;

public abstract class Observer : Window
{
    public abstract void Update(WeatherData data);
}
