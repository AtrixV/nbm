

using System.Globalization;

internal static class Program
{
  // [STAThread]
  private static async Task Main()
  {
    var culture = new CultureInfo("en-US");
    CultureInfo.DefaultThreadCurrentCulture = culture;
    CultureInfo.DefaultThreadCurrentUICulture = culture;
    
    

    ApplicationConfiguration.Initialize();

    Application.Run(new MainForm());
  }
}
