namespace SmartHomeSystem
{
  public class EventLogger
  {
    private readonly List<string> log = new List<string>();

    public void Log(string message)
    {
      // Implement adding a message to the log with a timestamp.
      log.Add(message);
    }

    public void ShowLog()
    {
      // Implement displaying the log entries in the console.
      Console.WriteLine("Log:");
      foreach (string message in log)
      {
        Console.WriteLine(message);
      }
    }
  }
}
