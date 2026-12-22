partial class StarterPage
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
        this.label2 = new System.Windows.Forms.Label();
        this.label1 = new System.Windows.Forms.Label();
        this.SuspendLayout();
        //
        // button2
        //
        this.button2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.button2.Location = new System.Drawing.Point(438, 217);
        this.button2.Size = new System.Drawing.Size(170, 50);
        this.button2.TabIndex = 2;
        this.button2.Text = " SQLite";
        this.button2.UseVisualStyleBackColor = true;
        this.button2.Click += this.button2_Click;
        //
        // button1
        //
        this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.button1.Location = new System.Drawing.Point(185, 217);
        this.button1.Size = new System.Drawing.Size(170, 50);
        this.button1.TabIndex = 2;
        this.button1.Text = " PostgreSQL";
        this.button1.UseVisualStyleBackColor = true;
        this.button1.Click += this.button1_Click;
        //
        // label2
        //
        this.label2.AutoSize = true;
        this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.label2.Location = new System.Drawing.Point(284, 73);
        this.label2.Size = new System.Drawing.Size(232, 27);
        this.label2.TabIndex = 1;
        this.label2.Text = "Выберите базу данных";
        //
        // label1
        //
        this.label1.AutoSize = true;
        this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.label1.Location = new System.Drawing.Point(12, 27);
        this.label1.Size = new System.Drawing.Size(776, 40);
        this.label1.TabIndex = 0;
        this.label1.Text = " Отсутствует подключение к Базе данных";
        this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // StarterPage
        //
        this.Controls.Add(this.button2);
        this.Controls.Add(this.button1);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Size = new System.Drawing.Size(800, 450);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
}
