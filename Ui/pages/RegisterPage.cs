public partial class RegisterPage : UserControl
{
  private readonly IdentityAuthService? _authService;

  public RegisterPage() : this(null)
  {
  }

  public RegisterPage(IdentityAuthService? authService)
  {
    _authService = authService;
    InitializeComponent();
  }

  private async void registerButton_Click(object? sender, System.EventArgs e)
  {
    if (string.IsNullOrWhiteSpace(userNameBox.Text) ||
        string.IsNullOrWhiteSpace(PassBox.Text) ||
        string.IsNullOrWhiteSpace(confirmPassBox.Text))
    {
      MessageBox.Show(this, "Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return;
    }

    if (!string.Equals(PassBox.Text, confirmPassBox.Text, StringComparison.Ordinal))
    {
      MessageBox.Show(this, "Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return;
    }

    if (_authService is null)
    {
      MessageBox.Show(this, "Сервис регистрации не настроен.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      return;
    }

    registerButton.Enabled = false;
    try
    {
      var result = await _authService.RegisterAsync(userNameBox.Text, PassBox.Text);
      if (result.Succeeded)
      {
        MessageBox.Show(this, "Аккаунт создан. Теперь войдите.", "Регистрация завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);
        if (FindForm() is MainForm mainForm)
          mainForm.pageManager.Navigate("Login");
        return;
      }

      var errors = string.Join(Environment.NewLine, result.Errors.Select(error => error.Description));
      MessageBox.Show(this, errors, "Не удалось зарегистрироваться", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    catch (Exception ex)
    {
      MessageBox.Show(this, $"Ошибка регистрации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    finally
    {
      registerButton.Enabled = true;
    }
  }

  private void backButton_Click(object? sender, System.EventArgs e)
  {
    if (FindForm() is MainForm mainForm)
      mainForm.pageManager.Navigate("Login");
  }
}
