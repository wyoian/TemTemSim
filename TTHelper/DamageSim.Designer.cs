namespace TTHelper
{
    partial class DamageSim
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.ddlDefender = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLevelLeft = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtLevelRight = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ddlLeft = new System.Windows.Forms.ComboBox();
            this.richCounter = new System.Windows.Forms.RichTextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtSpatk = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.ddlAttacker = new System.Windows.Forms.ComboBox();
            this.txtAttack = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTypes = new System.Windows.Forms.Label();
            this.txtLevelmax = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCatchMultiplier = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // ddlDefender
            // 
            this.ddlDefender.FormattingEnabled = true;
            this.ddlDefender.Location = new System.Drawing.Point(179, 21);
            this.ddlDefender.Name = "ddlDefender";
            this.ddlDefender.Size = new System.Drawing.Size(171, 21);
            this.ddlDefender.TabIndex = 0;
            this.ddlDefender.SelectedIndexChanged += new System.EventHandler(this.ddlDefender_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(138, 101);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Simulate";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Attacker";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(176, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Defender";
            // 
            // txtLevelLeft
            // 
            this.txtLevelLeft.Location = new System.Drawing.Point(138, 1);
            this.txtLevelLeft.Name = "txtLevelLeft";
            this.txtLevelLeft.Size = new System.Drawing.Size(35, 20);
            this.txtLevelLeft.TabIndex = 5;
            this.txtLevelLeft.Text = "100";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Attack";
            // 
            // txtLevelRight
            // 
            this.txtLevelRight.Location = new System.Drawing.Point(267, 1);
            this.txtLevelRight.Name = "txtLevelRight";
            this.txtLevelRight.Size = new System.Drawing.Size(33, 20);
            this.txtLevelRight.TabIndex = 7;
            this.txtLevelRight.Text = "70";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(232, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Level";
            // 
            // ddlLeft
            // 
            this.ddlLeft.FormattingEnabled = true;
            this.ddlLeft.Location = new System.Drawing.Point(44, 74);
            this.ddlLeft.Name = "ddlLeft";
            this.ddlLeft.Size = new System.Drawing.Size(205, 21);
            this.ddlLeft.TabIndex = 1;
            // 
            // richCounter
            // 
            this.richCounter.Enabled = false;
            this.richCounter.Location = new System.Drawing.Point(7, 130);
            this.richCounter.Name = "richCounter";
            this.richCounter.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.richCounter.Size = new System.Drawing.Size(277, 219);
            this.richCounter.TabIndex = 47;
            this.richCounter.Text = "";
            this.richCounter.Visible = false;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(90, 51);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(35, 13);
            this.label23.TabIndex = 65;
            this.label23.Text = "Spatk";
            // 
            // txtSpatk
            // 
            this.txtSpatk.Location = new System.Drawing.Point(138, 48);
            this.txtSpatk.Name = "txtSpatk";
            this.txtSpatk.Size = new System.Drawing.Size(35, 20);
            this.txtSpatk.TabIndex = 66;
            this.txtSpatk.Text = "100";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(4, 77);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(34, 13);
            this.label24.TabIndex = 67;
            this.label24.Text = "Move";
            // 
            // ddlAttacker
            // 
            this.ddlAttacker.FormattingEnabled = true;
            this.ddlAttacker.Location = new System.Drawing.Point(4, 21);
            this.ddlAttacker.Name = "ddlAttacker";
            this.ddlAttacker.Size = new System.Drawing.Size(169, 21);
            this.ddlAttacker.TabIndex = 68;
            // 
            // txtAttack
            // 
            this.txtAttack.Location = new System.Drawing.Point(45, 48);
            this.txtAttack.Name = "txtAttack";
            this.txtAttack.Size = new System.Drawing.Size(35, 20);
            this.txtAttack.TabIndex = 69;
            this.txtAttack.Text = "100";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(96, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 70;
            this.label5.Text = "Level";
            // 
            // lblTypes
            // 
            this.lblTypes.AutoSize = true;
            this.lblTypes.Location = new System.Drawing.Point(179, 50);
            this.lblTypes.Name = "lblTypes";
            this.lblTypes.Size = new System.Drawing.Size(36, 13);
            this.lblTypes.TabIndex = 71;
            this.lblTypes.Text = "Types";
            // 
            // txtLevelmax
            // 
            this.txtLevelmax.Location = new System.Drawing.Point(317, 1);
            this.txtLevelmax.Name = "txtLevelmax";
            this.txtLevelmax.Size = new System.Drawing.Size(33, 20);
            this.txtLevelmax.TabIndex = 72;
            this.txtLevelmax.Text = "75";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(303, 4);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(10, 13);
            this.label6.TabIndex = 73;
            this.label6.Text = "-";
            // 
            // txtCatchMultiplier
            // 
            this.txtCatchMultiplier.Location = new System.Drawing.Point(302, 75);
            this.txtCatchMultiplier.Name = "txtCatchMultiplier";
            this.txtCatchMultiplier.Size = new System.Drawing.Size(33, 20);
            this.txtCatchMultiplier.TabIndex = 74;
            this.txtCatchMultiplier.Text = "1.8";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(238, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 13);
            this.label7.TabIndex = 75;
            this.label7.Text = "Status Catch Multiplier";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(356, 4);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Hp/Def";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(386, 334);
            this.chart1.TabIndex = 76;
            this.chart1.Text = "chart1";
            this.chart1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.chart1_MouseMove_1);
            // 
            // DamageSim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 399);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtCatchMultiplier);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtLevelmax);
            this.Controls.Add(this.lblTypes);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtAttack);
            this.Controls.Add(this.ddlAttacker);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.txtSpatk);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.richCounter);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtLevelRight);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtLevelLeft);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ddlLeft);
            this.Controls.Add(this.ddlDefender);
            this.Name = "DamageSim";
            this.Text = "DamageSim";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ddlDefender;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLevelLeft;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtLevelRight;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddlLeft;
        private System.Windows.Forms.RichTextBox richCounter;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtSpatk;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.ComboBox ddlAttacker;
        private System.Windows.Forms.TextBox txtAttack;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTypes;
        private System.Windows.Forms.TextBox txtLevelmax;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCatchMultiplier;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}

