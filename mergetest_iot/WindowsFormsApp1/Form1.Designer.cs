namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI controls
        private System.Windows.Forms.GroupBox groupBoxLeft;
        private System.Windows.Forms.Panel panelLeftDrop;
        private System.Windows.Forms.Label lblLeftDropText;
        private System.Windows.Forms.Label lblLeftPath;
        private System.Windows.Forms.TextBox txtLeftPath;
        private System.Windows.Forms.Button btnLeftBrowse;
        private System.Windows.Forms.Label lblLeftOffset;
        private System.Windows.Forms.NumericUpDown nudLeftOffset;
        private System.Windows.Forms.Button btnLeftClear;
        private System.Windows.Forms.Label lblLeftCrcLabel;
        private System.Windows.Forms.TextBox txtLeftCrc;
        private System.Windows.Forms.Label lblLeftCrcAddrLabel;
        private System.Windows.Forms.TextBox txtLeftCrcAddr;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.TextBox txtProject;
        private System.Windows.Forms.Label lblStage;
        private System.Windows.Forms.TextBox txtStage;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.TextBox txtVersion;

        private System.Windows.Forms.GroupBox groupBoxRight;
        private System.Windows.Forms.Panel panelRightDrop;
        private System.Windows.Forms.Label lblRightDropText;
        private System.Windows.Forms.Label lblRightPath;
        private System.Windows.Forms.TextBox txtRightPath;
        private System.Windows.Forms.Button btnRightBrowse;
        private System.Windows.Forms.Label lblRightOffset;
        private System.Windows.Forms.NumericUpDown nudRightOffset;
        private System.Windows.Forms.Button btnRightClear;
        private System.Windows.Forms.Label lblRightCrcLabel;
        private System.Windows.Forms.TextBox txtRightCrc;
        private System.Windows.Forms.Label lblRightCrcAddrLabel;
        private System.Windows.Forms.TextBox txtRightCrcAddr;

        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxLeft = new System.Windows.Forms.GroupBox();
            this.panelLeftDrop = new System.Windows.Forms.Panel();
            this.lblLeftDropText = new System.Windows.Forms.Label();
            this.txtLeftPath = new System.Windows.Forms.TextBox();
            this.btnLeftClear = new System.Windows.Forms.Button();
            this.btnLeftBrowse = new System.Windows.Forms.Button();
            this.lblLeftOffset = new System.Windows.Forms.Label();
            this.nudLeftOffset = new System.Windows.Forms.NumericUpDown();
            this.lblLeftCrcLabel = new System.Windows.Forms.Label();
            this.txtLeftCrc = new System.Windows.Forms.TextBox();
            this.lblLeftCrcAddrLabel = new System.Windows.Forms.Label();
            this.txtLeftCrcAddr = new System.Windows.Forms.TextBox();
            this.lblLeftPath = new System.Windows.Forms.Label();
            this.lblProject = new System.Windows.Forms.Label();
            this.txtProject = new System.Windows.Forms.TextBox();
            this.lblStage = new System.Windows.Forms.Label();
            this.txtStage = new System.Windows.Forms.TextBox();
            this.lblVersion = new System.Windows.Forms.Label();
            this.txtVersion = new System.Windows.Forms.TextBox();
            this.groupBoxRight = new System.Windows.Forms.GroupBox();
            this.checkBox_IOT = new System.Windows.Forms.CheckBox();
            this.panelRightDrop = new System.Windows.Forms.Panel();
            this.lblRightDropText = new System.Windows.Forms.Label();
            this.txtRightPath = new System.Windows.Forms.TextBox();
            this.btnRightClear = new System.Windows.Forms.Button();
            this.btnRightBrowse = new System.Windows.Forms.Button();
            this.lblRightOffset = new System.Windows.Forms.Label();
            this.nudRightOffset = new System.Windows.Forms.NumericUpDown();
            this.lblRightCrcLabel = new System.Windows.Forms.Label();
            this.txtRightCrc = new System.Windows.Forms.TextBox();
            this.lblRightCrcAddrLabel = new System.Windows.Forms.Label();
            this.txtRightCrcAddr = new System.Windows.Forms.TextBox();
            this.lblRightPath = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.groupBoxLeft.SuspendLayout();
            this.panelLeftDrop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLeftOffset)).BeginInit();
            this.groupBoxRight.SuspendLayout();
            this.panelRightDrop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRightOffset)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxLeft
            // 
            this.groupBoxLeft.Controls.Add(this.panelLeftDrop);
            this.groupBoxLeft.Controls.Add(this.btnLeftBrowse);
            this.groupBoxLeft.Controls.Add(this.lblLeftOffset);
            this.groupBoxLeft.Controls.Add(this.nudLeftOffset);
            this.groupBoxLeft.Controls.Add(this.lblLeftCrcLabel);
            this.groupBoxLeft.Controls.Add(this.txtLeftCrc);
            this.groupBoxLeft.Controls.Add(this.lblLeftCrcAddrLabel);
            this.groupBoxLeft.Controls.Add(this.txtLeftCrcAddr);
            this.groupBoxLeft.Location = new System.Drawing.Point(12, 12);
            this.groupBoxLeft.Name = "groupBoxLeft";
            this.groupBoxLeft.Size = new System.Drawing.Size(384, 395);
            this.groupBoxLeft.TabIndex = 0;
            this.groupBoxLeft.TabStop = false;
            this.groupBoxLeft.Text = "文件 A";
            // 
            // panelLeftDrop
            // 
            this.panelLeftDrop.AllowDrop = true;
            this.panelLeftDrop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelLeftDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLeftDrop.Controls.Add(this.lblLeftDropText);
            this.panelLeftDrop.Controls.Add(this.txtLeftPath);
            this.panelLeftDrop.Controls.Add(this.btnLeftClear);
            this.panelLeftDrop.Location = new System.Drawing.Point(12, 24);
            this.panelLeftDrop.Name = "panelLeftDrop";
            this.panelLeftDrop.Size = new System.Drawing.Size(346, 220);
            this.panelLeftDrop.TabIndex = 0;
            this.panelLeftDrop.DragDrop += new System.Windows.Forms.DragEventHandler(this.panelLeftDrop_DragDrop);
            this.panelLeftDrop.DragEnter += new System.Windows.Forms.DragEventHandler(this.panelLeftDrop_DragEnter);
            // 
            // lblLeftDropText
            // 
            this.lblLeftDropText.AutoSize = true;
            this.lblLeftDropText.Location = new System.Drawing.Point(40, 90);
            this.lblLeftDropText.Name = "lblLeftDropText";
            this.lblLeftDropText.Size = new System.Drawing.Size(223, 15);
            this.lblLeftDropText.TabIndex = 0;
            this.lblLeftDropText.Text = "把 .hex 或 .bin 文件拖到此处";
            // 
            // txtLeftPath
            // 
            this.txtLeftPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLeftPath.Location = new System.Drawing.Point(3, 168);
            this.txtLeftPath.Multiline = true;
            this.txtLeftPath.Name = "txtLeftPath";
            this.txtLeftPath.ReadOnly = true;
            this.txtLeftPath.Size = new System.Drawing.Size(330, 40);
            this.txtLeftPath.TabIndex = 1;
            // 
            // btnLeftClear
            // 
            this.btnLeftClear.Location = new System.Drawing.Point(323, -1);
            this.btnLeftClear.Name = "btnLeftClear";
            this.btnLeftClear.Size = new System.Drawing.Size(28, 24);
            this.btnLeftClear.TabIndex = 5;
            this.btnLeftClear.Text = "X";
            this.btnLeftClear.Click += new System.EventHandler(this.btnLeftClear_Click);
            // 
            // btnLeftBrowse
            // 
            this.btnLeftBrowse.Location = new System.Drawing.Point(12, 280);
            this.btnLeftBrowse.Name = "btnLeftBrowse";
            this.btnLeftBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnLeftBrowse.TabIndex = 2;
            this.btnLeftBrowse.Text = "浏览...";
            this.btnLeftBrowse.Click += new System.EventHandler(this.btnLeftBrowse_Click);
            // 
            // lblLeftOffset
            // 
            this.lblLeftOffset.AutoSize = true;
            this.lblLeftOffset.Location = new System.Drawing.Point(99, 287);
            this.lblLeftOffset.Name = "lblLeftOffset";
            this.lblLeftOffset.Size = new System.Drawing.Size(93, 15);
            this.lblLeftOffset.TabIndex = 3;
            this.lblLeftOffset.Text = "偏移 (Hex):";
            // 
            // nudLeftOffset
            // 
            this.nudLeftOffset.Hexadecimal = true;
            this.nudLeftOffset.Location = new System.Drawing.Point(198, 282);
            this.nudLeftOffset.Maximum = new decimal(new int[] {
            -1,
            255,
            255,
            0});
            this.nudLeftOffset.Name = "nudLeftOffset";
            this.nudLeftOffset.Size = new System.Drawing.Size(160, 25);
            this.nudLeftOffset.TabIndex = 4;
            this.nudLeftOffset.ValueChanged += new System.EventHandler(this.nudLeftOffset_ValueChanged);
            // 
            // lblLeftCrcLabel
            // 
            this.lblLeftCrcLabel.AutoSize = true;
            this.lblLeftCrcLabel.Location = new System.Drawing.Point(12, 320);
            this.lblLeftCrcLabel.Name = "lblLeftCrcLabel";
            this.lblLeftCrcLabel.Size = new System.Drawing.Size(111, 15);
            this.lblLeftCrcLabel.TabIndex = 6;
            this.lblLeftCrcLabel.Text = "CRC32_Jflash:";
            // 
            // txtLeftCrc
            // 
            this.txtLeftCrc.Location = new System.Drawing.Point(129, 316);
            this.txtLeftCrc.Name = "txtLeftCrc";
            this.txtLeftCrc.ReadOnly = true;
            this.txtLeftCrc.Size = new System.Drawing.Size(229, 25);
            this.txtLeftCrc.TabIndex = 7;
            // 
            // lblLeftCrcAddrLabel
            // 
            this.lblLeftCrcAddrLabel.AutoSize = true;
            this.lblLeftCrcAddrLabel.Location = new System.Drawing.Point(12, 350);
            this.lblLeftCrcAddrLabel.Name = "lblLeftCrcAddrLabel";
            this.lblLeftCrcAddrLabel.Size = new System.Drawing.Size(69, 15);
            this.lblLeftCrcAddrLabel.TabIndex = 8;
            this.lblLeftCrcAddrLabel.Text = "CRC地址:";
            // 
            // txtLeftCrcAddr
            // 
            this.txtLeftCrcAddr.Location = new System.Drawing.Point(129, 346);
            this.txtLeftCrcAddr.Name = "txtLeftCrcAddr";
            this.txtLeftCrcAddr.ReadOnly = true;
            this.txtLeftCrcAddr.Size = new System.Drawing.Size(229, 25);
            this.txtLeftCrcAddr.TabIndex = 9;
            // 
            // lblLeftPath
            // 
            this.lblLeftPath.AutoSize = true;
            this.lblLeftPath.Location = new System.Drawing.Point(3, 168);
            this.lblLeftPath.MaximumSize = new System.Drawing.Size(330, 0);
            this.lblLeftPath.Name = "lblLeftPath";
            this.lblLeftPath.Size = new System.Drawing.Size(82, 0);
            this.lblLeftPath.TabIndex = 1;
            this.lblLeftPath.Text = "未加载文件";
            // 
            // lblProject
            // 
            this.lblProject.AutoSize = true;
            this.lblProject.Location = new System.Drawing.Point(12, 436);
            this.lblProject.Name = "lblProject";
            this.lblProject.Size = new System.Drawing.Size(60, 15);
            this.lblProject.TabIndex = 10;
            this.lblProject.Text = "项目号:";
            // 
            // txtProject
            // 
            this.txtProject.Location = new System.Drawing.Point(75, 432);
            this.txtProject.Name = "txtProject";
            this.txtProject.Size = new System.Drawing.Size(100, 25);
            this.txtProject.TabIndex = 11;
            // 
            // lblStage
            // 
            this.lblStage.AutoSize = true;
            this.lblStage.Location = new System.Drawing.Point(194, 435);
            this.lblStage.Name = "lblStage";
            this.lblStage.Size = new System.Drawing.Size(45, 15);
            this.lblStage.TabIndex = 12;
            this.lblStage.Text = "阶段:";
            // 
            // txtStage
            // 
            this.txtStage.Location = new System.Drawing.Point(244, 431);
            this.txtStage.Name = "txtStage";
            this.txtStage.Size = new System.Drawing.Size(60, 25);
            this.txtStage.TabIndex = 13;
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(316, 434);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(60, 15);
            this.lblVersion.TabIndex = 14;
            this.lblVersion.Text = "版本号:";
            // 
            // txtVersion
            // 
            this.txtVersion.Location = new System.Drawing.Point(376, 430);
            this.txtVersion.Name = "txtVersion";
            this.txtVersion.Size = new System.Drawing.Size(80, 25);
            this.txtVersion.TabIndex = 15;
            // 
            // groupBoxRight
            // 
            this.groupBoxRight.Controls.Add(this.checkBox_IOT);
            this.groupBoxRight.Controls.Add(this.panelRightDrop);
            this.groupBoxRight.Controls.Add(this.btnRightBrowse);
            this.groupBoxRight.Controls.Add(this.lblRightOffset);
            this.groupBoxRight.Controls.Add(this.nudRightOffset);
            this.groupBoxRight.Controls.Add(this.lblRightCrcLabel);
            this.groupBoxRight.Controls.Add(this.txtRightCrc);
            this.groupBoxRight.Controls.Add(this.lblRightCrcAddrLabel);
            this.groupBoxRight.Controls.Add(this.txtRightCrcAddr);
            this.groupBoxRight.Location = new System.Drawing.Point(402, 12);
            this.groupBoxRight.Name = "groupBoxRight";
            this.groupBoxRight.Size = new System.Drawing.Size(370, 395);
            this.groupBoxRight.TabIndex = 1;
            this.groupBoxRight.TabStop = false;
            this.groupBoxRight.Text = "文件 B";
            // 
            // checkBox_IOT
            // 
            this.checkBox_IOT.AutoSize = true;
            this.checkBox_IOT.Location = new System.Drawing.Point(14, 373);
            this.checkBox_IOT.Name = "checkBox_IOT";
            this.checkBox_IOT.Size = new System.Drawing.Size(141, 19);
            this.checkBox_IOT.TabIndex = 10;
            this.checkBox_IOT.Text = "checkBox_IOTen";
            this.checkBox_IOT.UseVisualStyleBackColor = true;
            this.checkBox_IOT.CheckedChanged += new System.EventHandler(this.checkBox_IOT_CheckedChanged);
            // 
            // panelRightDrop
            // 
            this.panelRightDrop.AllowDrop = true;
            this.panelRightDrop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelRightDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRightDrop.Controls.Add(this.lblRightDropText);
            this.panelRightDrop.Controls.Add(this.txtRightPath);
            this.panelRightDrop.Controls.Add(this.btnRightClear);
            this.panelRightDrop.Location = new System.Drawing.Point(12, 24);
            this.panelRightDrop.Name = "panelRightDrop";
            this.panelRightDrop.Size = new System.Drawing.Size(346, 220);
            this.panelRightDrop.TabIndex = 0;
            this.panelRightDrop.DragDrop += new System.Windows.Forms.DragEventHandler(this.panelRightDrop_DragDrop);
            this.panelRightDrop.DragEnter += new System.Windows.Forms.DragEventHandler(this.panelRightDrop_DragEnter);
            // 
            // lblRightDropText
            // 
            this.lblRightDropText.AutoSize = true;
            this.lblRightDropText.Location = new System.Drawing.Point(40, 90);
            this.lblRightDropText.Name = "lblRightDropText";
            this.lblRightDropText.Size = new System.Drawing.Size(223, 15);
            this.lblRightDropText.TabIndex = 0;
            this.lblRightDropText.Text = "把 .hex 或 .bin 文件拖到此处";
            // 
            // txtRightPath
            // 
            this.txtRightPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRightPath.Location = new System.Drawing.Point(3, 168);
            this.txtRightPath.Multiline = true;
            this.txtRightPath.Name = "txtRightPath";
            this.txtRightPath.ReadOnly = true;
            this.txtRightPath.Size = new System.Drawing.Size(330, 40);
            this.txtRightPath.TabIndex = 1;
            // 
            // btnRightClear
            // 
            this.btnRightClear.Location = new System.Drawing.Point(317, -1);
            this.btnRightClear.Name = "btnRightClear";
            this.btnRightClear.Size = new System.Drawing.Size(28, 24);
            this.btnRightClear.TabIndex = 5;
            this.btnRightClear.Text = "X";
            this.btnRightClear.Click += new System.EventHandler(this.btnRightClear_Click);
            // 
            // btnRightBrowse
            // 
            this.btnRightBrowse.Location = new System.Drawing.Point(12, 280);
            this.btnRightBrowse.Name = "btnRightBrowse";
            this.btnRightBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnRightBrowse.TabIndex = 2;
            this.btnRightBrowse.Text = "浏览...";
            this.btnRightBrowse.Click += new System.EventHandler(this.btnRightBrowse_Click);
            // 
            // lblRightOffset
            // 
            this.lblRightOffset.AutoSize = true;
            this.lblRightOffset.Location = new System.Drawing.Point(98, 287);
            this.lblRightOffset.Name = "lblRightOffset";
            this.lblRightOffset.Size = new System.Drawing.Size(93, 15);
            this.lblRightOffset.TabIndex = 3;
            this.lblRightOffset.Text = "偏移 (Hex):";
            // 
            // nudRightOffset
            // 
            this.nudRightOffset.Hexadecimal = true;
            this.nudRightOffset.Location = new System.Drawing.Point(198, 282);
            this.nudRightOffset.Maximum = new decimal(new int[] {
            -1,
            255,
            255,
            0});
            this.nudRightOffset.Name = "nudRightOffset";
            this.nudRightOffset.Size = new System.Drawing.Size(160, 25);
            this.nudRightOffset.TabIndex = 4;
            this.nudRightOffset.ValueChanged += new System.EventHandler(this.nudRightOffset_ValueChanged);
            // 
            // lblRightCrcLabel
            // 
            this.lblRightCrcLabel.AutoSize = true;
            this.lblRightCrcLabel.Location = new System.Drawing.Point(12, 320);
            this.lblRightCrcLabel.Name = "lblRightCrcLabel";
            this.lblRightCrcLabel.Size = new System.Drawing.Size(111, 15);
            this.lblRightCrcLabel.TabIndex = 6;
            this.lblRightCrcLabel.Text = "CRC32_Jflash:";
            // 
            // txtRightCrc
            // 
            this.txtRightCrc.Location = new System.Drawing.Point(129, 316);
            this.txtRightCrc.Name = "txtRightCrc";
            this.txtRightCrc.ReadOnly = true;
            this.txtRightCrc.Size = new System.Drawing.Size(229, 25);
            this.txtRightCrc.TabIndex = 7;
            // 
            // lblRightCrcAddrLabel
            // 
            this.lblRightCrcAddrLabel.AutoSize = true;
            this.lblRightCrcAddrLabel.Location = new System.Drawing.Point(12, 350);
            this.lblRightCrcAddrLabel.Name = "lblRightCrcAddrLabel";
            this.lblRightCrcAddrLabel.Size = new System.Drawing.Size(69, 15);
            this.lblRightCrcAddrLabel.TabIndex = 8;
            this.lblRightCrcAddrLabel.Text = "CRC地址:";
            // 
            // txtRightCrcAddr
            // 
            this.txtRightCrcAddr.Location = new System.Drawing.Point(129, 346);
            this.txtRightCrcAddr.Name = "txtRightCrcAddr";
            this.txtRightCrcAddr.ReadOnly = true;
            this.txtRightCrcAddr.Size = new System.Drawing.Size(229, 25);
            this.txtRightCrcAddr.TabIndex = 9;
            // 
            // lblRightPath
            // 
            this.lblRightPath.AutoSize = true;
            this.lblRightPath.Location = new System.Drawing.Point(-3, 168);
            this.lblRightPath.Name = "lblRightPath";
            this.lblRightPath.Size = new System.Drawing.Size(82, 15);
            this.lblRightPath.TabIndex = 1;
            this.lblRightPath.Text = "未加载文件";
            // 
            // btnGenerate
            // 
            this.btnGenerate.Enabled = false;
            this.btnGenerate.Location = new System.Drawing.Point(496, 424);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(100, 36);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "生成";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Hex or Bin|*.hex;*.bin|Hex files|*.hex|Bin files|*.bin|All files|*.*";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "Intel HEX|*.hex|All files|*.*";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 473);
            this.Controls.Add(this.groupBoxLeft);
            this.Controls.Add(this.groupBoxRight);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.lblProject);
            this.Controls.Add(this.txtProject);
            this.Controls.Add(this.lblStage);
            this.Controls.Add(this.txtStage);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.txtVersion);
            this.Name = "Form1";
            this.Text = "MergeTool v0.3";
            this.groupBoxLeft.ResumeLayout(false);
            this.groupBoxLeft.PerformLayout();
            this.panelLeftDrop.ResumeLayout(false);
            this.panelLeftDrop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLeftOffset)).EndInit();
            this.groupBoxRight.ResumeLayout(false);
            this.groupBoxRight.PerformLayout();
            this.panelRightDrop.ResumeLayout(false);
            this.panelRightDrop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRightOffset)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBox_IOT;
    }
}

