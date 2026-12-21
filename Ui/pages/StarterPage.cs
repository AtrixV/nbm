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
      mainForm.NavigateTo(new PostgresqlAddPage());
    }
  }
  private void button2_Click(object? sender, System.EventArgs e)
  {
    if (FindForm() is MainForm mainForm)
    {
      mainForm.NavigateTo(new SqliteAddPage());
    }
  }
}