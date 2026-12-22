public partial class LoginPage : UserControl
{
  public LoginPage()
  {
    InitializeComponent();
  }

  private void nextButton_Click(object? sender, System.EventArgs e)
  {
    if (string.IsNullOrWhiteSpace(this.userNameBox.Text) || string.IsNullOrWhiteSpace(this.PassBox.Text))
    {
      MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      return;
    }
    
    
  }
}