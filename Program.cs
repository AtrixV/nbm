using System.Windows.Forms;
using DotNetEnv;
using Npgsql;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

internal static class Program
{
  // [STAThread]
  private static async Task Main()
  {
    

    ApplicationConfiguration.Initialize();

    Application.Run(new MainForm());
  }
}
