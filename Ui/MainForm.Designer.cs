partial class MainForm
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
    //     this.dataGridView1 = new System.Windows.Forms.DataGridView();
    //     this.emptyStateLabel = new System.Windows.Forms.Label();
    //     this.groupBox1 = new System.Windows.Forms.GroupBox();
    //     this.button2 = new System.Windows.Forms.Button();
    //     this.button1 = new System.Windows.Forms.Button();
    //     this.label1 = new System.Windows.Forms.Label();
    //     this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
    //     this.label2 = new System.Windows.Forms.Label();
    //     this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
    //     this.label3 = new System.Windows.Forms.Label();
    //     this.comboBox1 = new System.Windows.Forms.ComboBox();
    //     this.statusStrip1 = new System.Windows.Forms.StatusStrip();
    //     this.recordsStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
    //     this.dateRangeStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
    //     this.loadProgressBar = new System.Windows.Forms.ToolStripProgressBar();
    //     ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
    //     this.groupBox1.SuspendLayout();
    //     this.SuspendLayout();
    //     //
    //     // dataGridView1
    //     //
    //     this.dataGridView1.AllowUserToAddRows = false;
    //     this.dataGridView1.AllowUserToDeleteRows = true;
    //     this.dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top |
    //         System.Windows.Forms.AnchorStyles.Bottom |
    //         System.Windows.Forms.AnchorStyles.Left |
    //         System.Windows.Forms.AnchorStyles.Right;
    //     this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    //     this.dataGridView1.Location = new System.Drawing.Point(12, 58);
    //     this.dataGridView1.ReadOnly = true;
    //     this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
    //     this.dataGridView1.Size = new System.Drawing.Size(776, 380);
    //     this.dataGridView1.TabIndex = 10;
    //     //
    //     // emptyStateLabel
    //     //
    //     this.emptyStateLabel.Anchor = this.dataGridView1.Anchor;
    //     this.emptyStateLabel.BackColor = System.Drawing.SystemColors.Window;
    //     this.emptyStateLabel.Location = this.dataGridView1.Location;
    //     this.emptyStateLabel.Size = this.dataGridView1.Size;
    //     this.emptyStateLabel.Text = "Нет данных за выбранный период. Нажмите «Загрузить за месяц».";
    //     this.emptyStateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    //     this.emptyStateLabel.Visible = false;
    //     //
    //     // groupBox1
    //     //
    //     this.groupBox1.Controls.Add(this.button2);
    //     this.groupBox1.Controls.Add(this.button1);
    //     this.groupBox1.Controls.Add(this.label1);
    //     this.groupBox1.Controls.Add(this.dateTimePicker1);
    //     this.groupBox1.Controls.Add(this.label2);
    //     this.groupBox1.Controls.Add(this.dateTimePicker2);
    //     this.groupBox1.Controls.Add(this.label3);
    //     this.groupBox1.Controls.Add(this.comboBox1);
    //     this.groupBox1.Location = new System.Drawing.Point(12, 2);
    //     this.groupBox1.Size = new System.Drawing.Size(776, 50);
    //     this.groupBox1.TabIndex = 9;
    //     this.groupBox1.TabStop = false;
    //     this.groupBox1.Text = "Фильтр";
    //     //
    //     // button2
    //     //
    //     this.button2.Location = new System.Drawing.Point(619, 15);
    //     this.button2.Size = new System.Drawing.Size(139, 30);
    //     this.button2.TabIndex = 9;
    //     this.button2.Text = "Загрузить за месяц";
    //     this.button2.UseVisualStyleBackColor = true;
    //     //
    //     // button1
    //     //
    //     this.button1.Location = new System.Drawing.Point(487, 15);
    //     this.button1.Size = new System.Drawing.Size(100, 30);
    //     this.button1.TabIndex = 9;
    //     this.button1.Text = "Показать";
    //     this.button1.UseVisualStyleBackColor = true;
    //     //
    //     // label1
    //     //
    //     this.label1.AutoSize = true;
    //     this.label1.Location = new System.Drawing.Point(2, 22);
    //     this.label1.Size = new System.Drawing.Size(46, 16);
    //     this.label1.TabIndex = 3;
    //     this.label1.Text = "Дата с:";
    //     //
    //     // dateTimePicker1
    //     //
    //     this.dateTimePicker1.CustomFormat = "dd.MM.yyyy";
    //     this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
    //     this.dateTimePicker1.Location = new System.Drawing.Point(54, 15);
    //     this.dateTimePicker1.Size = new System.Drawing.Size(105, 30);
    //     this.dateTimePicker1.TabIndex = 5;
    //     //
    //     // label2
    //     //
    //     this.label2.AutoSize = true;
    //     this.label2.Location = new System.Drawing.Point(165, 22);
    //     this.label2.Size = new System.Drawing.Size(21, 16);
    //     this.label2.TabIndex = 6;
    //     this.label2.Text = "по:";
    //     //
    //     // dateTimePicker2
    //     //
    //     this.dateTimePicker2.CustomFormat = "dd.MM.yyyy";
    //     this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
    //     this.dateTimePicker2.Location = new System.Drawing.Point(192, 15);
    //     this.dateTimePicker2.Size = new System.Drawing.Size(105, 31);
    //     this.dateTimePicker2.TabIndex = 5;
    //     //
    //     // label3
    //     //
    //     this.label3.AutoSize = true;
    //     this.label3.Location = new System.Drawing.Point(309, 22);
    //     this.label3.Size = new System.Drawing.Size(51, 16);
    //     this.label3.TabIndex = 7;
    //     this.label3.Text = "Валюта:";
    //     //
    //     // comboBox1
    //     //
    //     this.comboBox1.FormattingEnabled = true;
    //     this.comboBox1.Location = new System.Drawing.Point(366, 15);
    //     this.comboBox1.Size = new System.Drawing.Size(100, 30);
    //     this.comboBox1.TabIndex = 8;
    //     //
    //     // statusStrip1
    //     //
    //     this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
    //         this.recordsStatusLabel,
    //         this.dateRangeStatusLabel,
    //         this.loadProgressBar});
    //     this.statusStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
    //     this.statusStrip1.Location = new System.Drawing.Point(0, 443);
    //     this.statusStrip1.Size = new System.Drawing.Size(800, 22);
    //     this.statusStrip1.TabIndex = 11;
    //     //
    //     // recordsStatusLabel
    //     //
    //     this.recordsStatusLabel.Name = "recordsStatusLabel";
    //     this.recordsStatusLabel.Text = "Записей: 0";
    //     //
    //     // dateRangeStatusLabel
    //     //
    //     this.dateRangeStatusLabel.Name = "dateRangeStatusLabel";
    //     this.dateRangeStatusLabel.Spring = true;
    //     this.dateRangeStatusLabel.Text = "Даты в базе: проверка...";
    //     this.dateRangeStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
    //     //
    //     // loadProgressBar
    //     //
    //     this.loadProgressBar.Name = "loadProgressBar";
    //     this.loadProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
    //     this.loadProgressBar.MarqueeAnimationSpeed = 30;
    //     this.loadProgressBar.Visible = false;
    //     this.loadProgressBar.Width = 120;
    //     //
    //     // MainForm
    //     //
    //     this.ClientSize = new System.Drawing.Size(800, 465);
    //     this.Controls.Add(this.dataGridView1);
    //     this.Controls.Add(this.emptyStateLabel);
    //     this.Controls.Add(this.groupBox1);
    //     this.Controls.Add(this.statusStrip1);
    //     ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
    //     this.groupBox1.ResumeLayout(false);
    //     this.groupBox1.PerformLayout();
    //     this.ResumeLayout(false);
    //     this.PerformLayout();
    }

    #endregion

    // private System.Windows.Forms.Label label1;
    // private System.Windows.Forms.DateTimePicker dateTimePicker1;
    // private System.Windows.Forms.Label label2;
    // private System.Windows.Forms.DateTimePicker dateTimePicker2;
    // private System.Windows.Forms.Label label3;
    // private System.Windows.Forms.ComboBox comboBox1;
    // private System.Windows.Forms.GroupBox groupBox1;
    // private System.Windows.Forms.Button button1;
    // private System.Windows.Forms.Button button2;
    // private System.Windows.Forms.DataGridView dataGridView1;
    // private Label emptyStateLabel;
    // private System.Windows.Forms.StatusStrip statusStrip1;
    // private System.Windows.Forms.ToolStripStatusLabel recordsStatusLabel;
    // private System.Windows.Forms.ToolStripStatusLabel dateRangeStatusLabel;
    // private System.Windows.Forms.ToolStripProgressBar loadProgressBar;
}
