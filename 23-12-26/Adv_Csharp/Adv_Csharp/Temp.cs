using System;

namespace Adv_Csharp
{
    public class TemperatureSensor
    {
        public double Temperature { get; private set; }

        // Event raised whenever temperature exceeds 40°C
        public event Action<double>? TemperatureExceeded;

        public void UpdateTemperature(double newTemperature)
        {
            Temperature = newTemperature;
            Console.WriteLine($"Sensor updated to {Temperature}°C");

            if (Temperature > 40)
            {
                TemperatureExceeded?.Invoke(Temperature);
            }
        }
    }

    public class TemperatureMonitoring
    {
        // 1. Subscriber method: SendAlert
        public void SendAlert(double temp)
        {
            Console.WriteLine($"   [ALERT] Warning! Temperature exceeded 40°C: {temp}°C");
        }

        // 2. Subscriber method: LogTemperature
        public void LogTemperature(double temp)
        {
            Console.WriteLine($"   [LOG] Recorded high temperature: {temp}°C");
        }

        public void Run()
        {
            Console.WriteLine("=== Exercise 3: Temperature Monitoring using Events ===");

            TemperatureSensor sensor = new TemperatureSensor();

            // 3. Subscribe both methods
            sensor.TemperatureExceeded += SendAlert;
            sensor.TemperatureExceeded += LogTemperature;

            // 4. Test using temperatures 30, 38, 42 and 45
            sensor.UpdateTemperature(30);
            sensor.UpdateTemperature(38);
            sensor.UpdateTemperature(42);
            sensor.UpdateTemperature(45);

            // 5. Unsubscribe SendAlert()
            Console.WriteLine("\nUnsubscribing SendAlert()...");
            sensor.TemperatureExceeded -= SendAlert;

            // 6. Update temperature to 50 and observe the difference
            sensor.UpdateTemperature(50);

            Console.WriteLine();
        }
    }
}