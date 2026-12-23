#nullable enable

partial class RegisterPage
{
  private System.ComponentModel.IContainer? components = null;

  protected override void Dispose(bool disposing)
  {
    if (disposing && (components != null))
    {
      components.Dispose();
    }
    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  private void InitializeComponent()
  {
    this.titleLabel = new System.Windows.Forms.Label();
    this.userNameLabel = new System.Windows.Forms.Label();
    this.passwordLabel = new System.Windows.Forms.Label();
    this.confirmPasswordLabel = new System.Windows.Forms.Label();
    this.passwordHintLabel = new System.Windows.Forms.Label();
    this.userNameBox = new System.Windows.Forms.TextBox();
    this.PassBox = new System.Windows.Forms.TextBox();
    this.confirmPassBox = new System.Windows.Forms.TextBox();
    this.registerButton = new System.Windows.Forms.Button();
    this.backButton = new System.Windows.Forms.Button();
    this.SuspendLayout();
    //
    // titleLabel
    //
    this.titleLabel.AutoSize = false;
    this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
    this.titleLabel.Location = new System.Drawing.Point(12, 12);
    this.titleLabel.Size = new System.Drawing.Size(776, 32);
    this.titleLabel.Text = "Регистрация";
    this.titleLabel.TextAlign = ContentAlignment.MiddleCenter;
    //
    // userNameLabel
    //
    this.userNameLabel.AutoSize = true;
    this.userNameLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.userNameLabel.Location = new System.Drawing.Point(250, 140);
    this.userNameLabel.Size = new System.Drawing.Size(151, 22);
    this.userNameLabel.Text = "Имя пользователя";
    //
    // passwordLabel
    //
    this.passwordLabel.AutoSize = true;
    this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.passwordLabel.Location = new System.Drawing.Point(250, 185);
    this.passwordLabel.Size = new System.Drawing.Size(62, 22);
    this.passwordLabel.Text = "Пароль";
    //
    // confirmPasswordLabel
    //
    this.confirmPasswordLabel.AutoSize = true;
    this.confirmPasswordLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.confirmPasswordLabel.Location = new System.Drawing.Point(250, 230);
    this.confirmPasswordLabel.Size = new System.Drawing.Size(136, 22);
    this.confirmPasswordLabel.Text = "Повторите пароль";
    //
    // passwordHintLabel
    //
    this.passwordHintLabel.AutoSize = true;
    this.passwordHintLabel.Location = new System.Drawing.Point(250, 270);
    this.passwordHintLabel.Size = new System.Drawing.Size(0, 15);
    this.passwordHintLabel.Text = "Минимум 8 символов: заглавная и строчная буквы, цифра и спецсимвол.";
    //
    // userNameBox
    //
    this.userNameBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.userNameBox.Location = new System.Drawing.Point(410, 138);
    this.userNameBox.Size = new System.Drawing.Size(220, 29);
    this.userNameBox.TabIndex = 0;
    //
    // PassBox
    //
    this.PassBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.PassBox.Location = new System.Drawing.Point(410, 183);
    this.PassBox.Size = new System.Drawing.Size(220, 29);
    this.PassBox.TabIndex = 1;
    this.PassBox.UseSystemPasswordChar = true;
    //
    // confirmPassBox
    //
    this.confirmPassBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.confirmPassBox.Location = new System.Drawing.Point(410, 228);
    this.confirmPassBox.Size = new System.Drawing.Size(220, 29);
    this.confirmPassBox.TabIndex = 2;
    this.confirmPassBox.UseSystemPasswordChar = true;
    //
    // registerButton
    //
    this.registerButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.registerButton.Location = new System.Drawing.Point(435, 318);
    this.registerButton.Size = new System.Drawing.Size(170, 32);
    this.registerButton.TabIndex = 4;
    this.registerButton.Text = "Создать аккаунт";
    this.registerButton.UseVisualStyleBackColor = true;
    this.registerButton.Click += this.registerButton_Click;
    //
    // backButton
    //
    this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.backButton.Location = new System.Drawing.Point(295, 318);
    this.backButton.Size = new System.Drawing.Size(120, 32);
    this.backButton.TabIndex = 3;
    this.backButton.Text = "Назад";
    this.backButton.UseVisualStyleBackColor = true;
    this.backButton.Click += this.backButton_Click;
    //
    // RegisterPage
    //
    this.Controls.Add(this.titleLabel);
    this.Controls.Add(this.userNameLabel);
    this.Controls.Add(this.passwordLabel);
    this.Controls.Add(this.confirmPasswordLabel);
    this.Controls.Add(this.passwordHintLabel);
    this.Controls.Add(this.userNameBox);
    this.Controls.Add(this.PassBox);
    this.Controls.Add(this.confirmPassBox);
    this.Controls.Add(this.registerButton);
    this.Controls.Add(this.backButton);
    this.Size = new System.Drawing.Size(800, 450);
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  #endregion

  private System.Windows.Forms.Label titleLabel = null!;
  private System.Windows.Forms.Label userNameLabel = null!;
  private System.Windows.Forms.Label passwordLabel = null!;
  private System.Windows.Forms.Label confirmPasswordLabel = null!;
  private System.Windows.Forms.Label passwordHintLabel = null!;
  private System.Windows.Forms.TextBox userNameBox = null!;
  private System.Windows.Forms.TextBox PassBox = null!;
  private System.Windows.Forms.TextBox confirmPassBox = null!;
  private System.Windows.Forms.Button registerButton = null!;
  private System.Windows.Forms.Button backButton = null!;
}
