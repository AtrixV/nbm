partial class PostgresqlAddPage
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
        this.label7 = new System.Windows.Forms.Label();
        this.panel2 = new System.Windows.Forms.Panel();
        this.DbBox = new System.Windows.Forms.TextBox();
        this.PassBox = new System.Windows.Forms.TextBox();
        this.UserBox = new System.Windows.Forms.TextBox();
        this.PortBox = new System.Windows.Forms.TextBox();
        this.HostBox = new System.Windows.Forms.TextBox();
        this.panel1 = new System.Windows.Forms.Panel();
        this.label6 = new System.Windows.Forms.Label();
        this.label5 = new System.Windows.Forms.Label();
        this.label4 = new System.Windows.Forms.Label();
        this.label3 = new System.Windows.Forms.Label();
        this.label1 = new System.Windows.Forms.Label();
        this.label2 = new System.Windows.Forms.Label();
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.panel3.SuspendLayout();
        this.panel2.SuspendLayout();
        this.panel1.SuspendLayout();
        this.SuspendLayout();
        //
        // button2
        //
        this.button2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.button2.Location = new System.Drawing.Point(552, 386);
        this.button2.Size = new System.Drawing.Size(140, 30);
        this.button2.TabIndex = 7;
        this.button2.Text = "Подключиться";
        this.button2.UseVisualStyleBackColor = true;
        this.button2.Click += this.NextButton_Click;
        //
        // button1
        //
        this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.button1.Location = new System.Drawing.Point(698, 386);
        this.button1.Size = new System.Drawing.Size(90, 30);
        this.button1.TabIndex = 7;
        this.button1.Text = "Отмена";
        this.button1.UseVisualStyleBackColor = true;
        this.button1.Click += this.CancelButton_Click;
        //
        // panel3
        //
        this.panel3.Controls.Add(this.label7);
        this.panel3.Controls.Add(this.panel2);
        this.panel3.Controls.Add(this.panel1);
        this.panel3.Location = new System.Drawing.Point(218, 120);
        this.panel3.Size = new System.Drawing.Size(360, 210);
        this.panel3.TabIndex = 6;
        //
        // label7
        //
        this.label7.AutoSize = true;
        this.label7.Location = new System.Drawing.Point(217, 180);
        this.label7.Size = new System.Drawing.Size(135, 16);
        this.label7.TabIndex = 2;
        this.label7.Text = "* - обязательные поля";
        //
        // panel2
        //
        this.panel2.Controls.Add(this.DbBox);
        this.panel2.Controls.Add(this.PassBox);
        this.panel2.Controls.Add(this.UserBox);
        this.panel2.Controls.Add(this.PortBox);
        this.panel2.Controls.Add(this.HostBox);
        this.panel2.Location = new System.Drawing.Point(128, 12);
        this.panel2.Size = new System.Drawing.Size(224, 162);
        this.panel2.TabIndex = 5;
        //
        // DbBox
        //
        this.DbBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.DbBox.Location = new System.Drawing.Point(12, 124);
        this.DbBox.Size = new System.Drawing.Size(200, 22);
        this.DbBox.TabIndex = 4;
        //
        // PassBox
        //
        this.PassBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.PassBox.Location = new System.Drawing.Point(12, 96);
        this.PassBox.Size = new System.Drawing.Size(200, 22);
        this.PassBox.TabIndex = 4;
        //
        // UserBox
        //
        this.UserBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.UserBox.Location = new System.Drawing.Point(12, 68);
        this.UserBox.Size = new System.Drawing.Size(200, 22);
        this.UserBox.TabIndex = 4;
        this.UserBox.Text = "postgres";
        //
        // PortBox
        //
        this.PortBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.PortBox.Location = new System.Drawing.Point(12, 40);
        this.PortBox.Size = new System.Drawing.Size(200, 22);
        this.PortBox.TabIndex = 4;
        this.PortBox.Text = "5432";
        //
        // HostBox
        //
        this.HostBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.HostBox.Location = new System.Drawing.Point(12, 12);
        this.HostBox.Size = new System.Drawing.Size(200, 22);
        this.HostBox.TabIndex = 4;
        this.HostBox.Text = "localhost";
        //
        // panel1
        //
        this.panel1.Controls.Add(this.label6);
        this.panel1.Controls.Add(this.label5);
        this.panel1.Controls.Add(this.label4);
        this.panel1.Controls.Add(this.label3);
        this.panel1.Controls.Add(this.label1);
        this.panel1.Location = new System.Drawing.Point(12, 12);
        this.panel1.Size = new System.Drawing.Size(104, 162);
        this.panel1.TabIndex = 5;
        //
        // label6
        //
        this.label6.AutoSize = true;
        this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.label6.Location = new System.Drawing.Point(12, 130);
        this.label6.Size = new System.Drawing.Size(72, 22);
        this.label6.TabIndex = 0;
        this.label6.Text = "Database";
        //
        // label5
        //
        this.label5.AutoSize = true;
        this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.label5.Location = new System.Drawing.Point(12, 102);
        this.label5.Size = new System.Drawing.Size(80, 22);
        this.label5.TabIndex = 0;
        this.label5.Text = "Password*";
        //
        // label4
        //
        this.label4.AutoSize = true;
        this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.label4.Location = new System.Drawing.Point(12, 74);
        this.label4.Size = new System.Drawing.Size(85, 22);
        this.label4.TabIndex = 0;
        this.label4.Text = "Username*";
        //
        // label3
        //
        this.label3.AutoSize = true;
        this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.label3.Location = new System.Drawing.Point(12, 40);
        this.label3.Size = new System.Drawing.Size(41, 22);
        this.label3.TabIndex = 0;
        this.label3.Text = "Port*";
        //
        // label1
        //
        this.label1.AutoSize = true;
        this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.label1.Location = new System.Drawing.Point(12, 12);
        this.label1.Size = new System.Drawing.Size(45, 22);
        this.label1.TabIndex = 0;
        this.label1.Text = "Host*";
        //
        // label2
        //
        this.label2.AutoSize = true;
        this.label2.Cursor = System.Windows.Forms.Cursors.Default;
        this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.label2.Location = new System.Drawing.Point(12, 12);
        this.label2.Size = new System.Drawing.Size(776, 32);
        this.label2.TabIndex = 1;
        this.label2.Text = "Добавьте Данные для подключения к базе данных PostgreSQL";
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
        // PostgresqlAddPage
        //
        this.Controls.Add(this.button2);
        this.Controls.Add(this.button1);
        this.Controls.Add(this.panel3);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.statusStrip1);
        this.Size = new System.Drawing.Size(800, 450);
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
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.Panel panel2;
    private System.Windows.Forms.Panel panel3;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.TextBox HostBox;
    private System.Windows.Forms.TextBox PortBox;
    private System.Windows.Forms.TextBox UserBox;
    private System.Windows.Forms.TextBox PassBox;
    private System.Windows.Forms.TextBox DbBox;
}
