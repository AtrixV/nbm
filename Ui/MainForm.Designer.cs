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
        this.label2 = new System.Windows.Forms.Label();
        this.label1 = new System.Windows.Forms.Label();
        this.mainpanel = new System.Windows.Forms.Panel();
        //
        // label2
        //
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(474, 499);
        this.label2.Size = new System.Drawing.Size(38, 16);
        this.label2.TabIndex = 2;
        this.label2.Text = "label2";
        //
        // label1
        //
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(824, 363);
        this.label1.Size = new System.Drawing.Size(36, 16);
        this.label1.TabIndex = 1;
        this.label1.Text = "label1";
        //
        // mainpanel
        //
        this.mainpanel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
        this.mainpanel.Location = new System.Drawing.Point(0, 0);
        this.mainpanel.MaximumSize = new System.Drawing.Size(800, 450);
        this.mainpanel.MinimumSize = new System.Drawing.Size(800, 450);
        this.mainpanel.Size = new System.Drawing.Size(800, 450);
        this.mainpanel.TabIndex = 0;
        //
        // MainForm
        //
        this.ClientSize = new System.Drawing.Size(900, 550);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.mainpanel);
        this.MaximizeBox = false;
        this.MaximumSize = new System.Drawing.Size(900, 550);
        this.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(900, 550);
        this.Resize += (s, e) => CenterPanel();
    }

    #endregion


    private System.Windows.Forms.Panel mainpanel;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
}
