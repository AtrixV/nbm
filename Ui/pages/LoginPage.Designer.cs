partial class LoginPage
{
  /// <summary>
  ///  Required designer variable.
  /// </summary>
  private System.ComponentModel.IContainer? components = null;

  /// <summary>
  ///  Clean up any resources being used.
  /// </summary>
  /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
  protected override void Dispose(bool disposing)
  {
    if (disposing && (components != null))
    {
      components.Dispose();
    }
    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  /// <summary>
  ///  Required method for Designer support - do not modify
  ///  the contents of this method with the code editor.
  /// </summary>
  private void InitializeComponent()
  {
    this.nextButton = new System.Windows.Forms.Button();
    this.registerButton = new System.Windows.Forms.Button();
    this.panel3 = new System.Windows.Forms.Panel();
    this.label7 = new System.Windows.Forms.Label();
    this.panel2 = new System.Windows.Forms.Panel();
    this.PassBox = new System.Windows.Forms.TextBox();
    this.userNameBox = new System.Windows.Forms.TextBox();
    this.panel1 = new System.Windows.Forms.Panel();
    this.label3 = new System.Windows.Forms.Label();
    this.label1 = new System.Windows.Forms.Label();
    this.label2 = new System.Windows.Forms.Label();
    this.statusStrip1 = new System.Windows.Forms.StatusStrip();
    this.panel3.SuspendLayout();
    this.panel2.SuspendLayout();
    this.panel1.SuspendLayout();
    this.SuspendLayout();
    //
    // nextButton
    //
    this.nextButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.nextButton.Location = new System.Drawing.Point(459, 320);
    this.nextButton.Size = new System.Drawing.Size(123, 30);
    this.nextButton.TabIndex = 7;
    this.nextButton.Text = "Войти";
    this.nextButton.UseVisualStyleBackColor = true;
    this.nextButton.Click += this.nextButton_Click;
    //
    // registerButton
    //
    this.registerButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.registerButton.Location = new System.Drawing.Point(320, 320);
    this.registerButton.Size = new System.Drawing.Size(123, 30);
    this.registerButton.TabIndex = 8;
    this.registerButton.Text = "Регистрация";
    this.registerButton.UseVisualStyleBackColor = true;
    this.registerButton.Click += this.registerButton_Click;
    //
    // panel3
    //
    this.panel3.Controls.Add(this.label7);
    this.panel3.Controls.Add(this.panel2);
    this.panel3.Controls.Add(this.panel1);
    this.panel3.Location = new System.Drawing.Point(219, 144);
    this.panel3.Size = new System.Drawing.Size(363, 117);
    this.panel3.TabIndex = 6;
    //
    // label7
    //
    this.label7.AutoSize = true;
    this.label7.Location = new System.Drawing.Point(217, 94);
    this.label7.Size = new System.Drawing.Size(135, 16);
    this.label7.TabIndex = 2;
    this.label7.Text = "* - обязательные поля";
    //
    // panel2
    //
    this.panel2.Controls.Add(this.PassBox);
    this.panel2.Controls.Add(this.userNameBox);
    this.panel2.Location = new System.Drawing.Point(128, 12);
    this.panel2.Size = new System.Drawing.Size(224, 70);
    this.panel2.TabIndex = 5;
    //
    // PassBox
    //
    this.PassBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.PassBox.Location = new System.Drawing.Point(12, 40);
    this.PassBox.Size = new System.Drawing.Size(200, 22);
    this.PassBox.TabIndex = 4;
    this.PassBox.Text = "";
    //
    // userNameBox
    //
    this.userNameBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.userNameBox.Location = new System.Drawing.Point(12, 12);
    this.userNameBox.Size = new System.Drawing.Size(200, 22);
    this.userNameBox.TabIndex = 4;
    this.userNameBox.Text = "";
    //
    // panel1
    //
    this.panel1.Controls.Add(this.label3);
    this.panel1.Controls.Add(this.label1);
    this.panel1.Location = new System.Drawing.Point(12, 12);
    this.panel1.Size = new System.Drawing.Size(104, 70);
    this.panel1.TabIndex = 5;
    //
    // label3
    //
    this.label3.AutoSize = true;
    this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.label3.Location = new System.Drawing.Point(12, 40);
    this.label3.Size = new System.Drawing.Size(80, 22);
    this.label3.TabIndex = 0;
    this.label3.Text = "Password*";
    //
    // label1
    //
    this.label1.AutoSize = true;
    this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.label1.Location = new System.Drawing.Point(12, 12);
    this.label1.Size = new System.Drawing.Size(87, 22);
    this.label1.TabIndex = 0;
    this.label1.Text = "UserName*";
    this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    //
    // label2
    //
    this.label2.AutoSize = false;
    this.label2.Cursor = System.Windows.Forms.Cursors.Default;
    this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
    this.label2.Location = new System.Drawing.Point(12, 12);
    this.label2.Size = new System.Drawing.Size(770, 32);
    this.label2.TabIndex = 1;
    this.label2.Text = "Вход";
    this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    //
    // statusStrip1
    //
    this.statusStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
    this.statusStrip1.Location = new System.Drawing.Point(0, 0);
    this.statusStrip1.Size = new System.Drawing.Size(800, 22);
    this.statusStrip1.TabIndex = 3;
    this.statusStrip1.Text = "statusStrip1";
    //
    // LoginPage
    //
    this.Controls.Add(this.nextButton);
    this.Controls.Add(this.registerButton);
    this.Controls.Add(this.panel3);
    this.Controls.Add(this.label2);
    this.Controls.Add(this.statusStrip1);
    this.Size = new System.Drawing.Size(794, 437);
    this.panel3.ResumeLayout(false);
    this.panel3.PerformLayout();
    this.panel2.ResumeLayout(false);
    this.panel1.ResumeLayout(false);
    this.panel1.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  #endregion

  private System.Windows.Forms.Label label1;
  private System.Windows.Forms.Label label2;
  private System.Windows.Forms.Label label3;
  private System.Windows.Forms.Label label7;
  private System.Windows.Forms.StatusStrip statusStrip1;
  private System.Windows.Forms.Panel panel1;
  private System.Windows.Forms.Panel panel2;
  private System.Windows.Forms.Panel panel3;
  private System.Windows.Forms.TextBox userNameBox;
  private System.Windows.Forms.TextBox PassBox;
  private System.Windows.Forms.Button nextButton;
  private System.Windows.Forms.Button registerButton;
}
