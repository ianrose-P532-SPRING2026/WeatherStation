namespace WeatherMonitoringApp;

public class WeatherStation : Subject
{
    private readonly Sensors _sensors;
    private readonly WeatherData _data;

    public WeatherStation(Sensors sensors)
    {
        _sensors = sensors;
        _data = new WeatherData();
    }

    // Called whenever new measurements are available
    public void MeasurementChanged()
    {
        // Pull data from sensors
        _data.Temperature = _sensors.GetTemperature();
        _data.Humidity = _sensors.GetHumidity();
        _data.Pressure = _sensors.GetPressure();

        // Notify all registered observers
        NotifyObservers(_data);
    }
}
