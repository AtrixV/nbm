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
        this.mainpanel = new System.Windows.Forms.Panel();
        //
        // mainpanel
        //
        this.mainpanel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
        this.mainpanel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
        this.mainpanel.Location = new System.Drawing.Point(0, 0);
        this.mainpanel.MaximumSize = new System.Drawing.Size(800, 450);
        this.mainpanel.MinimumSize = new System.Drawing.Size(800, 450);
        this.mainpanel.Size = new System.Drawing.Size(800, 450);
        this.mainpanel.TabIndex = 0;
        //
        // MainForm
        //
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.mainpanel);
        this.MaximizeBox = false;
        this.MaximumSize = new System.Drawing.Size(800, 450);
        this.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(800, 450);
        this.Resize += (s, e) => CenterPanel();
    }

    #endregion


    private System.Windows.Forms.Panel mainpanel;
}
