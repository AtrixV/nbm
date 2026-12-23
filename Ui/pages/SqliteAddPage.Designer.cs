using Microsoft.VisualBasic;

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
    this.NextButton = new System.Windows.Forms.Button();
    this.CancelButton = new System.Windows.Forms.Button();
    this.panel3 = new System.Windows.Forms.Panel();
    this.DbBox = new System.Windows.Forms.TextBox();
    this.label1 = new System.Windows.Forms.Label();
    this.label7 = new System.Windows.Forms.Label();
    this.label2 = new System.Windows.Forms.Label();
    this.statusStrip1 = new System.Windows.Forms.StatusStrip();
    this.panel3.SuspendLayout();
    this.SuspendLayout();
    //
    // NextButton
    //
    this.NextButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.NextButton.Location = new System.Drawing.Point(552, 392);
    this.NextButton.Size = new System.Drawing.Size(140, 30);
    this.NextButton.TabIndex = 7;
    this.NextButton.Text = "Подключиться";
    this.NextButton.UseVisualStyleBackColor = true;
    this.NextButton.Click += this.NextButton_Click;
    //
    // CancelButton
    //
    this.CancelButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.CancelButton.Location = new System.Drawing.Point(698, 392);
    this.CancelButton.Size = new System.Drawing.Size(90, 30);
    this.CancelButton.TabIndex = 7;
    this.CancelButton.Text = "Отмена";
    this.CancelButton.UseVisualStyleBackColor = true;
    this.CancelButton.Click += this.CancelButton_Click;
    //
    // panel3
    //
    this.panel3.Controls.Add(this.DbBox);
    this.panel3.Controls.Add(this.label1);
    this.panel3.Controls.Add(this.label7);
    this.panel3.Location = new System.Drawing.Point(232, 170);
    this.panel3.Size = new System.Drawing.Size(336, 71);
    this.panel3.TabIndex = 6;
    //
    // DbBox
    //
    this.DbBox.Location = new System.Drawing.Point(124, 12);
    this.DbBox.Size = new System.Drawing.Size(200, 22);
    this.DbBox.TabIndex = 4;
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
    this.label2.Size = new System.Drawing.Size(776, 32);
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
    this.Controls.Add(this.NextButton);
    this.Controls.Add(this.CancelButton);
    this.Controls.Add(this.panel3);
    this.Controls.Add(this.label2);
    this.Controls.Add(this.statusStrip1);
    this.Size = new System.Drawing.Size(800, 450);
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
  private System.Windows.Forms.Panel panel3;
  private System.Windows.Forms.TextBox DbBox;
  private System.Windows.Forms.Button NextButton;
  private System.Windows.Forms.Button CancelButton;
}