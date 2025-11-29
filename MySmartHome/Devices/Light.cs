namespace MySmartHome.Devices
{
  public class Light : ISmartDevice
  {
    private bool isOn;
    private double brightness = 1;

    public void HandleEvent(string eventType, object eventData)
    {
      // Implement handling "DayTimeChanged" event:
      // Turn on light in the morning, turn off light at night.
      if (eventType == "DayTimeChanged")
      {
        string timeOfDay = (string)eventData;
        if (timeOfDay.ToLower() == "night" && isOn)
        {
          isOn = false;
          Console.WriteLine("Light was turned off (Night).");
        }
        else if (timeOfDay.ToLower() == "morning" && !isOn)
        {
          isOn = true;
          Console.WriteLine("Light was turned on (Morning).");
        }
      }
    }

    public void Configure(Dictionary<string, object> settings)
    {
      // Implement configuring light parameters (e.g., brightness).
      if (settings.ContainsKey("brightness"))
      
      Console.WriteLine($"Light configured: Brightness={brightness * 100:F0}%.");
    }

    public void ExecuteCommand(string command)
    {
      // Implement manual control of the light (turn on/off).
      if (command.ToLower() == "on")
      {
        isOn = true;
        Console.WriteLine($"The Light was manually turned on.");
      }
      else if (command.ToLower() == "off")
      {
        isOn = false;
        Console.WriteLine($"The Light was manually turned off.");
      }
      else
      {
        Console.WriteLine($"Command '{command}' is not valid for Light.");
      }
    }
  }
}
