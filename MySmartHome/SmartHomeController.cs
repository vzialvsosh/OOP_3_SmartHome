using MySmartHome.Devices;

namespace SmartHomeSystem
{
  public class SmartHomeController
  {
    public event Action<string> OnDayTimeChanged;
    public event Action<int> OnTemperatureChanged;
    public event Action OnMotionDetected;

    private readonly List<ISmartDevice> devices = new List<ISmartDevice>();
    private readonly EventLogger logger = new EventLogger();

    public void RegisterDevice(ISmartDevice device)
    {
      // Implement adding a device to the devices list.
      devices.Add(device);
    }

    public void ChangeDayTime(string timeOfDay)
    {
      Console.WriteLine($"Event: Daytime was changed to {timeOfDay}.");
      logger.Log($"{DateTime.Now}: Daytime was changed to {timeOfDay}.");
      OnDayTimeChanged?.Invoke(timeOfDay);
    }

    public void ChangeTemperature(int temperature)
    {
      // Implement triggering the OnTemperatureChanged event and logging the event.
      Console.WriteLine($"Event: Tempreture was changed to {temperature}.");
      logger.Log($"{DateTime.Now}: Tempreture was changed to {temperature}.");
      OnTemperatureChanged?.Invoke(temperature);
    }

    public void DetectMotion()
    {
      // Implement triggering the OnMotionDetected event and logging the event.
      Console.WriteLine("Event: Motion was detected.");
      logger.Log($"{DateTime.Now}: Motion was detected.");
      OnMotionDetected?.Invoke();
    }

    public void TriggerDevice(string deviceName, string command)
    {
      // Implement finding the device by name, calling ExecuteCommand, and logging.
      foreach (ISmartDevice device in devices)
      {
        if (device.GetType().Name == deviceName)
        {
          device.ExecuteCommand(command);
          logger.Log($"{DateTime.Now}: {deviceName} exucuted command: {command}.");
          return;
        }
      }
      Console.WriteLine($"Error: device named {deviceName} was not found.");
      logger.Log($"{DateTime.Now}: Error: device named {deviceName} was not found.");
    }

    public void ShowLog()
    {
      // Implement showing the event log via logger.
      logger.ShowLog();
    }
  }
}
