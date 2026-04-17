namespace ScannerApp;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        cbScanners = new System.Windows.Forms.ComboBox();
        btnScan = new System.Windows.Forms.Button();
        pbPreview = new System.Windows.Forms.PictureBox();
        btnSave = new System.Windows.Forms.Button();
        btnRotate = new System.Windows.Forms.Button();
        cbDpi = new System.Windows.Forms.ComboBox();
        cbColor = new System.Windows.Forms.ComboBox();
        ((System.ComponentModel.ISupportInitialize)pbPreview).BeginInit();
        SuspendLayout();
        // 
        // cbScanners
        // 
        cbScanners.FormattingEnabled = true;
        cbScanners.Location = new System.Drawing.Point(23, 22);
        cbScanners.Name = "cbScanners";
        cbScanners.Size = new System.Drawing.Size(147, 23);
        cbScanners.TabIndex = 0;
        // 
        // btnScan
        // 
        btnScan.Location = new System.Drawing.Point(55, 151);
        btnScan.Name = "btnScan";
        btnScan.Size = new System.Drawing.Size(82, 25);
        btnScan.TabIndex = 1;
        btnScan.Text = "Skanuj";
        btnScan.UseVisualStyleBackColor = true;
        btnScan.Click += btnScan_Click;
        // 
        // pbPreview
        // 
        pbPreview.Location = new System.Drawing.Point(357, 22);
        pbPreview.Name = "pbPreview";
        pbPreview.Size = new System.Drawing.Size(406, 332);
        pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pbPreview.TabIndex = 2;
        pbPreview.TabStop = false;
        // 
        // btnSave
        // 
        btnSave.Location = new System.Drawing.Point(405, 382);
        btnSave.Name = "btnSave";
        btnSave.Size = new System.Drawing.Size(92, 32);
        btnSave.TabIndex = 3;
        btnSave.Text = "Zapisz";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        // 
        // btnRotate
        // 
        btnRotate.Location = new System.Drawing.Point(650, 381);
        btnRotate.Name = "btnRotate";
        btnRotate.Size = new System.Drawing.Size(80, 33);
        btnRotate.TabIndex = 4;
        btnRotate.Text = "Obróć 90";
        btnRotate.UseVisualStyleBackColor = true;
        btnRotate.Click += btnRotate_Click;
        // 
        // cbDpi
        // 
        cbDpi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cbDpi.FormattingEnabled = true;
        cbDpi.Location = new System.Drawing.Point(57, 62);
        cbDpi.Name = "cbDpi";
        cbDpi.Size = new System.Drawing.Size(83, 23);
        cbDpi.TabIndex = 5;
        // 
        // cbColor
        // 
        cbColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cbColor.FormattingEnabled = true;
        cbColor.Location = new System.Drawing.Point(57, 105);
        cbColor.Name = "cbColor";
        cbColor.Size = new System.Drawing.Size(80, 23);
        cbColor.TabIndex = 6;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(cbColor);
        Controls.Add(cbDpi);
        Controls.Add(btnRotate);
        Controls.Add(btnSave);
        Controls.Add(pbPreview);
        Controls.Add(btnScan);
        Controls.Add(cbScanners);
        Text = "Form1";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)pbPreview).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.ComboBox cbColor;

    private System.Windows.Forms.ComboBox cbDpi;

    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnRotate;

    private System.Windows.Forms.Button btnScan;
    private System.Windows.Forms.PictureBox pbPreview;

    private System.Windows.Forms.ComboBox cbScanners;

    #endregion
}
