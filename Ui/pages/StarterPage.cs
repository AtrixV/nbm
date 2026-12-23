public partial class StarterPage : UserControl
{

  public StarterPage()
  {
    InitializeComponent();
  }

  private void button1_Click(object? sender, System.EventArgs e)
  {
    if (FindForm() is MainForm mainForm)
    {
      mainForm.pageManager.Navigate("PostgreSQL");
    }
  }
  private void button2_Click(object? sender, System.EventArgs e)
  {
    if (FindForm() is MainForm mainForm)
    {
      mainForm.pageManager.Navigate("Sqlite");
    }
  }

  private void label2_Click(object sender, System.EventArgs e)
  {
  
  }
}