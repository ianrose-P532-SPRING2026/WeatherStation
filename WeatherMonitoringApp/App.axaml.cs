using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace WeatherMonitoringApp;

public partial class App : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Create sensors
            var sensors = new Sensors();

            // Create displays (separate windows)
            var current = new Displays.CurrentConditionsWindow();
            var stats = new Displays.StatsWindow();
            var forecast = new Displays.ForecastWindow();

            current.Show();
            stats.Show();
            forecast.Show();

            // Create weather station and wire displays
            var station = new WeatherStation(
                sensors,
                current,
                stats,
                forecast
            );

            // Simulate a measurement update
            station.MeasurementChanged();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
