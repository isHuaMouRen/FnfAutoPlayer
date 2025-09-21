namespace FnfAutoPlayer
{
    partial class Main_Form
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main_Form));
            this.label1 = new System.Windows.Forms.Label();
            this.button_ChartFileBroswer = new System.Windows.Forms.Button();
            this.groupBox_main = new System.Windows.Forms.GroupBox();
            this.label_ChartFileInfo = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.radioButton_Easy = new System.Windows.Forms.RadioButton();
            this.panel_ezNormHd = new System.Windows.Forms.Panel();
            this.radioButton_Normal = new System.Windows.Forms.RadioButton();
            this.radioButton_Hard = new System.Windows.Forms.RadioButton();
            this.panel_EreNig = new System.Windows.Forms.Panel();
            this.radioButton_Nightmare = new System.Windows.Forms.RadioButton();
            this.radioButton_Erect = new System.Windows.Forms.RadioButton();
            this.button_Start = new System.Windows.Forms.Button();
            this.textBox_ChartFile = new System.Windows.Forms.TextBox();
            this.label_Tip = new System.Windows.Forms.Label();
            this.button_Stop = new System.Windows.Forms.Button();
            this.groupBox_main.SuspendLayout();
            this.panel_ezNormHd.SuspendLayout();
            this.panel_EreNig.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "选择一个谱面:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_ChartFileBroswer
            // 
            this.button_ChartFileBroswer.Location = new System.Drawing.Point(325, 9);
            this.button_ChartFileBroswer.Name = "button_ChartFileBroswer";
            this.button_ChartFileBroswer.Size = new System.Drawing.Size(75, 23);
            this.button_ChartFileBroswer.TabIndex = 2;
            this.button_ChartFileBroswer.Text = "浏览...";
            this.button_ChartFileBroswer.UseVisualStyleBackColor = true;
            this.button_ChartFileBroswer.Click += new System.EventHandler(this.button_ChartFileBroswer_Click);
            // 
            // groupBox_main
            // 
            this.groupBox_main.Controls.Add(this.button_Start);
            this.groupBox_main.Controls.Add(this.panel_EreNig);
            this.groupBox_main.Controls.Add(this.panel_ezNormHd);
            this.groupBox_main.Controls.Add(this.label2);
            this.groupBox_main.Controls.Add(this.label_ChartFileInfo);
            this.groupBox_main.Enabled = false;
            this.groupBox_main.Location = new System.Drawing.Point(12, 38);
            this.groupBox_main.Name = "groupBox_main";
            this.groupBox_main.Size = new System.Drawing.Size(388, 137);
            this.groupBox_main.TabIndex = 3;
            this.groupBox_main.TabStop = false;
            this.groupBox_main.Text = "铺面信息";
            // 
            // label_ChartFileInfo
            // 
            this.label_ChartFileInfo.Location = new System.Drawing.Point(6, 19);
            this.label_ChartFileInfo.Name = "label_ChartFileInfo";
            this.label_ChartFileInfo.Size = new System.Drawing.Size(376, 23);
            this.label_ChartFileInfo.TabIndex = 0;
            this.label_ChartFileInfo.Text = "音符数: Easy-0  Normal-0  Hard-0  Erect-0  Nightmare-0";
            this.label_ChartFileInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(6, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "选择难度:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radioButton_Easy
            // 
            this.radioButton_Easy.Enabled = false;
            this.radioButton_Easy.Location = new System.Drawing.Point(0, 0);
            this.radioButton_Easy.Name = "radioButton_Easy";
            this.radioButton_Easy.Size = new System.Drawing.Size(56, 23);
            this.radioButton_Easy.TabIndex = 2;
            this.radioButton_Easy.TabStop = true;
            this.radioButton_Easy.Text = "Easy";
            this.radioButton_Easy.UseVisualStyleBackColor = true;
            this.radioButton_Easy.CheckedChanged += new System.EventHandler(this.RadioSelected);
            // 
            // panel_ezNormHd
            // 
            this.panel_ezNormHd.Controls.Add(this.radioButton_Hard);
            this.panel_ezNormHd.Controls.Add(this.radioButton_Normal);
            this.panel_ezNormHd.Controls.Add(this.radioButton_Easy);
            this.panel_ezNormHd.Location = new System.Drawing.Point(74, 42);
            this.panel_ezNormHd.Name = "panel_ezNormHd";
            this.panel_ezNormHd.Size = new System.Drawing.Size(204, 23);
            this.panel_ezNormHd.TabIndex = 3;
            // 
            // radioButton_Normal
            // 
            this.radioButton_Normal.Enabled = false;
            this.radioButton_Normal.Location = new System.Drawing.Point(62, 0);
            this.radioButton_Normal.Name = "radioButton_Normal";
            this.radioButton_Normal.Size = new System.Drawing.Size(70, 23);
            this.radioButton_Normal.TabIndex = 3;
            this.radioButton_Normal.TabStop = true;
            this.radioButton_Normal.Text = "Normal";
            this.radioButton_Normal.UseVisualStyleBackColor = true;
            this.radioButton_Normal.CheckedChanged += new System.EventHandler(this.RadioSelected);
            // 
            // radioButton_Hard
            // 
            this.radioButton_Hard.Enabled = false;
            this.radioButton_Hard.Location = new System.Drawing.Point(138, 0);
            this.radioButton_Hard.Name = "radioButton_Hard";
            this.radioButton_Hard.Size = new System.Drawing.Size(57, 23);
            this.radioButton_Hard.TabIndex = 4;
            this.radioButton_Hard.TabStop = true;
            this.radioButton_Hard.Text = "Hard";
            this.radioButton_Hard.UseVisualStyleBackColor = true;
            this.radioButton_Hard.CheckedChanged += new System.EventHandler(this.RadioSelected);
            // 
            // panel_EreNig
            // 
            this.panel_EreNig.Controls.Add(this.radioButton_Nightmare);
            this.panel_EreNig.Controls.Add(this.radioButton_Erect);
            this.panel_EreNig.Location = new System.Drawing.Point(74, 42);
            this.panel_EreNig.Name = "panel_EreNig";
            this.panel_EreNig.Size = new System.Drawing.Size(173, 23);
            this.panel_EreNig.TabIndex = 4;
            this.panel_EreNig.Visible = false;
            // 
            // radioButton_Nightmare
            // 
            this.radioButton_Nightmare.Enabled = false;
            this.radioButton_Nightmare.Location = new System.Drawing.Point(62, 0);
            this.radioButton_Nightmare.Name = "radioButton_Nightmare";
            this.radioButton_Nightmare.Size = new System.Drawing.Size(96, 23);
            this.radioButton_Nightmare.TabIndex = 3;
            this.radioButton_Nightmare.TabStop = true;
            this.radioButton_Nightmare.Text = "Nightmare";
            this.radioButton_Nightmare.UseVisualStyleBackColor = true;
            this.radioButton_Nightmare.CheckedChanged += new System.EventHandler(this.RadioSelected);
            // 
            // radioButton_Erect
            // 
            this.radioButton_Erect.Enabled = false;
            this.radioButton_Erect.Location = new System.Drawing.Point(0, 0);
            this.radioButton_Erect.Name = "radioButton_Erect";
            this.radioButton_Erect.Size = new System.Drawing.Size(56, 23);
            this.radioButton_Erect.TabIndex = 2;
            this.radioButton_Erect.TabStop = true;
            this.radioButton_Erect.Text = "Erect";
            this.radioButton_Erect.UseVisualStyleBackColor = true;
            this.radioButton_Erect.CheckedChanged += new System.EventHandler(this.RadioSelected);
            // 
            // button_Start
            // 
            this.button_Start.Enabled = false;
            this.button_Start.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_Start.Location = new System.Drawing.Point(6, 75);
            this.button_Start.Name = "button_Start";
            this.button_Start.Size = new System.Drawing.Size(376, 56);
            this.button_Start.TabIndex = 5;
            this.button_Start.Text = "准备";
            this.button_Start.UseVisualStyleBackColor = true;
            this.button_Start.Click += new System.EventHandler(this.button_Start_Click);
            // 
            // textBox_ChartFile
            // 
            this.textBox_ChartFile.Location = new System.Drawing.Point(104, 9);
            this.textBox_ChartFile.Name = "textBox_ChartFile";
            this.textBox_ChartFile.ReadOnly = true;
            this.textBox_ChartFile.Size = new System.Drawing.Size(215, 23);
            this.textBox_ChartFile.TabIndex = 1;
            // 
            // label_Tip
            // 
            this.label_Tip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Tip.Enabled = false;
            this.label_Tip.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Tip.Location = new System.Drawing.Point(12, 43);
            this.label_Tip.Name = "label_Tip";
            this.label_Tip.Size = new System.Drawing.Size(388, 97);
            this.label_Tip.TabIndex = 4;
            this.label_Tip.Text = "谱面已准备好\r\n在第一个音符时点击 \"空格键\" 开始自动打谱\r\n\r\n你可以随时点击下方的 \"结束\" 键来停止自动打谱";
            this.label_Tip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_Tip.Visible = false;
            // 
            // button_Stop
            // 
            this.button_Stop.Enabled = false;
            this.button_Stop.Location = new System.Drawing.Point(12, 143);
            this.button_Stop.Name = "button_Stop";
            this.button_Stop.Size = new System.Drawing.Size(388, 32);
            this.button_Stop.TabIndex = 5;
            this.button_Stop.Text = "结束";
            this.button_Stop.UseVisualStyleBackColor = true;
            this.button_Stop.Visible = false;
            this.button_Stop.Click += new System.EventHandler(this.button_Stop_Click);
            // 
            // Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(412, 187);
            this.Controls.Add(this.button_Stop);
            this.Controls.Add(this.label_Tip);
            this.Controls.Add(this.groupBox_main);
            this.Controls.Add(this.button_ChartFileBroswer);
            this.Controls.Add(this.textBox_ChartFile);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "Main_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fnf auto Player";
            this.groupBox_main.ResumeLayout(false);
            this.panel_ezNormHd.ResumeLayout(false);
            this.panel_EreNig.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_ChartFileBroswer;
        private System.Windows.Forms.GroupBox groupBox_main;
        private System.Windows.Forms.Label label_ChartFileInfo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel_ezNormHd;
        private System.Windows.Forms.RadioButton radioButton_Hard;
        private System.Windows.Forms.RadioButton radioButton_Normal;
        private System.Windows.Forms.RadioButton radioButton_Easy;
        private System.Windows.Forms.Panel panel_EreNig;
        private System.Windows.Forms.RadioButton radioButton_Nightmare;
        private System.Windows.Forms.RadioButton radioButton_Erect;
        private System.Windows.Forms.Button button_Start;
        private System.Windows.Forms.TextBox textBox_ChartFile;
        private System.Windows.Forms.Label label_Tip;
        private System.Windows.Forms.Button button_Stop;
    }
}

