partial class SqliteAddPage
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
    this.button2 = new System.Windows.Forms.Button();
    this.button1 = new System.Windows.Forms.Button();
    this.panel3 = new System.Windows.Forms.Panel();
    this.textBox1 = new System.Windows.Forms.TextBox();
    this.label1 = new System.Windows.Forms.Label();
    this.label7 = new System.Windows.Forms.Label();
    this.label2 = new System.Windows.Forms.Label();
    this.statusStrip1 = new System.Windows.Forms.StatusStrip();
    this.panel3.SuspendLayout();
    this.SuspendLayout();
    //
    // button2
    //
    this.button2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.button2.Location = new System.Drawing.Point(484, 398);
    this.button2.Size = new System.Drawing.Size(123, 30);
    this.button2.TabIndex = 7;
    this.button2.Text = "Подключиться";
    this.button2.UseVisualStyleBackColor = true;
    //
    // button1
    //
    this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.button1.Location = new System.Drawing.Point(619, 398);
    this.button1.Size = new System.Drawing.Size(90, 30);
    this.button1.TabIndex = 7;
    this.button1.Text = "Отмена";
    this.button1.UseVisualStyleBackColor = true;
    //
    // panel3
    //
    this.panel3.Controls.Add(this.textBox1);
    this.panel3.Controls.Add(this.label1);
    this.panel3.Controls.Add(this.label7);
    this.panel3.Location = new System.Drawing.Point(193, 177);
    this.panel3.Size = new System.Drawing.Size(336, 71);
    this.panel3.TabIndex = 6;
    //
    // textBox1
    //
    this.textBox1.Location = new System.Drawing.Point(124, 12);
    this.textBox1.Size = new System.Drawing.Size(200, 22);
    this.textBox1.TabIndex = 4;
    //
    // label1
    //
    this.label1.AutoSize = true;
    this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.label1.Location = new System.Drawing.Point(12, 12);
    this.label1.Size = new System.Drawing.Size(100, 22);
    this.label1.TabIndex = 0;
    this.label1.Text = "Data Source";
    //
    // label7
    //
    this.label7.AutoSize = true;
    this.label7.Location = new System.Drawing.Point(182, 48);
    this.label7.Size = new System.Drawing.Size(135, 16);
    this.label7.TabIndex = 2;
    this.label7.Text = "* - обязательные поля";
    //
    // label2
    //
    this.label2.AutoSize = true;
    this.label2.Cursor = System.Windows.Forms.Cursors.Default;
    this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
    this.label2.Location = new System.Drawing.Point(12, 12);
    this.label2.Size = new System.Drawing.Size(697, 32);
    this.label2.TabIndex = 1;
    this.label2.Text = "Добавьте Данные для подключения к базе данных SQLite";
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
    // SqliteAddPage
    //
    this.Controls.Add(this.button2);
    this.Controls.Add(this.button1);
    this.Controls.Add(this.panel3);
    this.Controls.Add(this.label2);
    this.Controls.Add(this.statusStrip1);
    this.Size = new System.Drawing.Size(721, 456);
    this.panel3.ResumeLayout(false);
    this.panel3.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  #endregion

  private System.Windows.Forms.Label label1;
  private System.Windows.Forms.Label label2;
  private System.Windows.Forms.Label label7;
  private System.Windows.Forms.StatusStrip statusStrip1;
  private System.Windows.Forms.TextBox textBox1;
  private System.Windows.Forms.Panel panel3;
  private System.Windows.Forms.Button button1;
  private System.Windows.Forms.Button button2;
}