

internal static class Program
{
  // [STAThread]
  private static async Task Main()
  {
    
    

    ApplicationConfiguration.Initialize();

    Application.Run(new MainForm());
  }
}
