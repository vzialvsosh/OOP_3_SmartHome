namespace MySmartHome.Devices
{
  public class Heater : ISmartDevice
  {
    private int minTemperature = 10;
    private bool isOn;

    public void HandleEvent(string eventType, object eventData)
    {
      // Implement handling "TemperatureChanged" event:
      // Turn on heater if temperature is below minTemperature.
      // Turn off heater if temperature is above or equal to minTemperature.
      if (eventType == "TemperatureChanged")
      {
        int temperature = (int)eventData;
        if (isOn && temperature >= minTemperature)
        {
          isOn = false;
          Console.WriteLine("Heater was turned off (Normal tempreture).");
        } else if (!isOn && temperature < minTemperature)
        {
          isOn = true;
          Console.WriteLine("Heater was turned on (Low tempreture).");
        }
      }
    }

    public void Configure(Dictionary<string, object> settings)
    {
      // Implement configuring the minimum temperature for turning on the heater.
      if (settings.ContainsKey("minTempreture"))
        minTemperature = (int)settings["minTemperature"];

      Console.WriteLine($"Heater configured: Min={minTemperature}°C.");
    }

    public void ExecuteCommand(string command)
    {
      // Implement manual control of the heater (turn on/off).
      if (command.ToLower() == "on")
      {
        isOn = true;
        Console.WriteLine($"The Heater was manually turned on.");
      }
      else if (command.ToLower() == "off")
      {
        isOn = false;
        Console.WriteLine($"The Heater was manually turned off.");
      }
      else
      {
        Console.WriteLine($"Command '{command}' is not valid for Light.");
      }
    }
  }
}
