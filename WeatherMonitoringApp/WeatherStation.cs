using WeatherMonitoringApp.Displays;

namespace WeatherMonitoringApp;

public class WeatherStation
{
    private readonly Sensors _sensors;
    private readonly WeatherData _data;

    private readonly CurrentConditionsWindow _current;
    private readonly StatsWindow _stats;
    private readonly ForecastWindow _forecast;

    public WeatherStation(
        Sensors sensors,
        CurrentConditionsWindow current,
        StatsWindow stats,
        ForecastWindow forecast)
    {
        _sensors = sensors;
        _current = current;
        _stats = stats;
        _forecast = forecast;

        _data = new WeatherData();
    }

    // Called whenever new measurements are available
    public void MeasurementChanged()
    {
        // Pull data from sensors
        _data.Temperature = _sensors.GetTemperature();
        _data.Humidity = _sensors.GetHumidity();
        _data.Pressure = _sensors.GetPressure();

        // Update all displays
        _current.Update(_data);
        _stats.Update(_data);
        _forecast.Update(_data);
    }
}
