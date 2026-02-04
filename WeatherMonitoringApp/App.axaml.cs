using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace WeatherMonitoringApp;

public partial class App : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var sensors = new Sensors();
            var station = new WeatherStation(sensors);

            var current = new Displays.CurrentConditionsWindow();
            var stats = new Displays.StatsWindow();
            var forecast = new Displays.ForecastWindow();

            current.Show();
            stats.Show();
            forecast.Show();

            // Register observers
            station.RegisterObserver(current);
            station.RegisterObserver(stats);
            station.RegisterObserver(forecast);

            // Simulate update
            station.MeasurementChanged();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
