namespace MySmartHome.Devices
{
  public class AirConditioner : ISmartDevice
  {
    private int minTemperature = 18;
    private int maxTemperature = 25;
    private bool isOn;

    public void HandleEvent(string eventType, object eventData)
    {
      if (eventType == "TemperatureChanged")
      {
        int temperature = (int)eventData;
        if (temperature > maxTemperature && !isOn)
        {
          isOn = true;
          Console.WriteLine("Air Conditioner turned on (High Temperature).");
        }
        else if (temperature < minTemperature && isOn)
        {
          isOn = false;
          Console.WriteLine("Air Conditioner turned off (Low Temperature).");
        }
      }
    }

    public void Configure(Dictionary<string, object> settings)
    {
      if (settings.ContainsKey("MinTemperature"))
        minTemperature = (int)settings["MinTemperature"];
      if (settings.ContainsKey("MaxTemperature"))
        maxTemperature = (int)settings["MaxTemperature"];

      Console.WriteLine($"Air Conditioner configured: Min={minTemperature}°C, Max={maxTemperature}°C.");
    }

    public void ExecuteCommand(string command)
    {
      if (command.ToLower() == "on")
      {
        isOn = true;
        Console.WriteLine("Air Conditioner was manually turned on.");
      }
      else if (command.ToLower() == "off")
      {
        isOn = false;
        Console.WriteLine("Air Conditioner was manually turned off.");
      }
      else
      {
        Console.WriteLine($"Command '{command}' is not valid for Air Conditioner.");
      }
    }
  }
}
