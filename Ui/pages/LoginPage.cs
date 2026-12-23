public partial class LoginPage : UserControl
{
  private readonly IdentityAuthService? _authService;

  public LoginPage() : this(null)
  {
  }

  public LoginPage(IdentityAuthService? authService)
  {
    _authService = authService;
    InitializeComponent();
    PassBox.UseSystemPasswordChar = true;
  }

  private async void nextButton_Click(object? sender, System.EventArgs e)
  {
    if (string.IsNullOrWhiteSpace(userNameBox.Text) || string.IsNullOrWhiteSpace(PassBox.Text))
    {
      MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      return;
    }

    if (_authService is null)
    {
      MessageBox.Show("Сервис входа не настроен.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      return;
    }

    nextButton.Enabled = false;
    try
    {
      var result = await _authService.LoginAsync(userNameBox.Text, PassBox.Text);
      if (result == LoginAttemptStatus.Success)
      {
        if (FindForm() is MainForm mainForm)
          mainForm.pageManager.Navigate("Rates");

        return;
      }

      var message = result == LoginAttemptStatus.LockedOut
        ? "Слишком много неудачных попыток. Попробуйте позже."
        : "Неверное имя пользователя или пароль.";

      MessageBox.Show(this, message, "Вход не выполнен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    catch (Exception ex)
    {
      MessageBox.Show(this, $"Не удалось выполнить вход: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    finally
    {
      nextButton.Enabled = true;
    }
  }

  private void registerButton_Click(object? sender, System.EventArgs e)
  {
    if (FindForm() is MainForm mainForm)
      mainForm.pageManager.Navigate("Register");
  }
}