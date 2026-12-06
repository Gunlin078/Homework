using System;

// Часть 1. Фабричный метод
public interface INotification
{
    string Send(string message);
}

public class EmailNotification : INotification
{
    public string Send(string message) => $"[EMAIL] {message}";
}

public class SmsNotification : INotification
{
    public string Send(string message) => $"[SMS] {message}";
}

public class PushNotification : INotification
{
    public string Send(string message) => $"[PUSH] {message}";
}

public static class NotificationFactory
{
    public static INotification CreateNotification(string kind)
    {
        return kind.ToLower() switch
        {
            "email" => new EmailNotification(),
            "sms" => new SmsNotification(),
            "push" => new PushNotification(),
            _ => throw new ArgumentException($"Неизвестный тип уведомления: {kind}")
        };
    }
}

// Часть 2. Адаптер
public class FahrenheitSensor
{
    private readonly double _temperatureF;

    public FahrenheitSensor(double temperatureF)
    {
        _temperatureF = temperatureF;
    }

    public double GetFahrenheit() => _temperatureF;
}

public interface ICelsiusSensor
{
    double GetCelsius();
}

public class CelsiusAdapter : ICelsiusSensor
{
    private readonly FahrenheitSensor _sensor;

    public CelsiusAdapter(FahrenheitSensor sensor)
    {
        _sensor = sensor ?? throw new ArgumentNullException(nameof(sensor));
    }

    public double GetCelsius() => (_sensor.GetFahrenheit() - 32) * 5.0 / 9.0;
}

public static class TemperatureViewer
{
    public static void ShowTemperature(ICelsiusSensor sensor)
    {
        Console.WriteLine($"{sensor.GetCelsius():F1} °C");
    }
}

// Часть 3. Стратегия
public interface IDeliveryStrategy
{
    double Cost(double weight);
}

public class StandardDelivery : IDeliveryStrategy
{
    public double Cost(double weight) => weight * 10.0;
}

public class ExpressDelivery : IDeliveryStrategy
{
    public double Cost(double weight) => weight * 25.0;
}

public class PickupDelivery : IDeliveryStrategy
{
    public double Cost(double weight) => 0.0;
}

public class Order
{
    public double Weight { get; }
    private IDeliveryStrategy _delivery;

    public Order(double weight, IDeliveryStrategy delivery)
    {
        Weight = weight;
        _delivery = delivery ?? throw new ArgumentNullException(nameof(delivery));
    }

    public void SetDelivery(IDeliveryStrategy delivery)
    {
        _delivery = delivery ?? throw new ArgumentNullException(nameof(delivery));
    }

    public double Total() => _delivery.Cost(Weight);
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== 1. Фабричный метод ===");
        var email = NotificationFactory.CreateNotification("email");
        var sms = NotificationFactory.CreateNotification("sms");
        var push = NotificationFactory.CreateNotification("push");

        Console.WriteLine(email.Send("Заказ готов"));
        Console.WriteLine(sms.Send("Заказ готов"));
        Console.WriteLine(push.Send("Заказ готов"));

        try
        {
            var pigeon = NotificationFactory.CreateNotification("pigeon");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }

        Console.WriteLine("\n=== 2. Адаптер ===");
        var fahrenheitSensor1 = new FahrenheitSensor(212);
        var adapter1 = new CelsiusAdapter(fahrenheitSensor1);
        TemperatureViewer.ShowTemperature(adapter1);

        var fahrenheitSensor2 = new FahrenheitSensor(32);
        var adapter2 = new CelsiusAdapter(fahrenheitSensor2);
        TemperatureViewer.ShowTemperature(adapter2);

        Console.WriteLine("\n=== 3. Стратегия ===");
        var order = new Order(2.0, new StandardDelivery());
        Console.WriteLine($"Стандартная доставка: {order.Total():F1}");

        order.SetDelivery(new ExpressDelivery());
        Console.WriteLine($"Экспресс-доставка: {order.Total():F1}");

        order.SetDelivery(new PickupDelivery());
        Console.WriteLine($"Самовывоз: {order.Total():F1}");
    }
}