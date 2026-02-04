using System.Collections.Generic;

namespace WeatherMonitoringApp;

public abstract class Subject
{
    private readonly List<Observer> _observers = new();

    public void RegisterObserver(Observer observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(Observer observer)
    {
        _observers.Remove(observer);
    }

    protected void NotifyObservers(WeatherData data)
    {
        foreach (var observer in _observers)
        {
            observer.Update(data);
        }
    }
}
