namespace whatgramming
{
    partial class frmLevel2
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
            components = new System.ComponentModel.Container();
            lblLvl2Title = new Label();
            lblTitle2 = new Label();
            lblQuestion2 = new Label();
            picQuestion2 = new PictureBox();
            btnAnswer1_2 = new Button();
            btnAnswer2_2 = new Button();
            btnAnswer3_2 = new Button();
            btnAnswer4_2 = new Button();
            tmrLevel2 = new System.Windows.Forms.Timer(components);
            btnExitL2 = new Button();
            lblTimer = new Label();
            ((System.ComponentModel.ISupportInitialize)picQuestion2).BeginInit();
            SuspendLayout();
            // 
            // lblLvl2Title
            // 
            lblLvl2Title.AutoSize = true;
            lblLvl2Title.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLvl2Title.Location = new Point(25, 19);
            lblLvl2Title.Name = "lblLvl2Title";
            lblLvl2Title.Size = new Size(147, 47);
            lblLvl2Title.TabIndex = 0;
            lblLvl2Title.Text = "LEVEL 2";
            // 
            // lblTitle2
            // 
            lblTitle2.AutoSize = true;
            lblTitle2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblTitle2.ForeColor = SystemColors.Control;
            lblTitle2.Location = new Point(66, 80);
            lblTitle2.Name = "lblTitle2";
            lblTitle2.Size = new Size(85, 30);
            lblTitle2.TabIndex = 1;
            lblTitle2.Text = "q_topic";
            // 
            // lblQuestion2
            // 
            lblQuestion2.AutoSize = true;
            lblQuestion2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestion2.ForeColor = SystemColors.Control;
            lblQuestion2.Location = new Point(66, 103);
            lblQuestion2.Name = "lblQuestion2";
            lblQuestion2.Size = new Size(157, 37);
            lblQuestion2.TabIndex = 2;
            lblQuestion2.Text = "q_question";
            // 
            // picQuestion2
            // 
            picQuestion2.Location = new Point(46, 168);
            picQuestion2.Name = "picQuestion2";
            picQuestion2.Size = new Size(216, 241);
            picQuestion2.TabIndex = 3;
            picQuestion2.TabStop = false;
            // 
            // btnAnswer1_2
            // 
            btnAnswer1_2.Location = new Point(312, 188);
            btnAnswer1_2.Name = "btnAnswer1_2";
            btnAnswer1_2.Size = new Size(172, 23);
            btnAnswer1_2.TabIndex = 4;
            btnAnswer1_2.Text = "button1";
            btnAnswer1_2.UseVisualStyleBackColor = true;
            btnAnswer1_2.Click += btnQuestion1_2_Click;
            // 
            // btnAnswer2_2
            // 
            btnAnswer2_2.Location = new Point(312, 238);
            btnAnswer2_2.Name = "btnAnswer2_2";
            btnAnswer2_2.Size = new Size(172, 23);
            btnAnswer2_2.TabIndex = 5;
            btnAnswer2_2.Text = "button2";
            btnAnswer2_2.UseVisualStyleBackColor = true;
            btnAnswer2_2.Click += btnQuestion2_2_Click;
            // 
            // btnAnswer3_2
            // 
            btnAnswer3_2.Location = new Point(312, 288);
            btnAnswer3_2.Name = "btnAnswer3_2";
            btnAnswer3_2.Size = new Size(172, 23);
            btnAnswer3_2.TabIndex = 6;
            btnAnswer3_2.Text = "button3";
            btnAnswer3_2.UseVisualStyleBackColor = true;
            btnAnswer3_2.Click += btnQuestion3_2_Click;
            // 
            // btnAnswer4_2
            // 
            btnAnswer4_2.Location = new Point(312, 335);
            btnAnswer4_2.Name = "btnAnswer4_2";
            btnAnswer4_2.Size = new Size(172, 23);
            btnAnswer4_2.TabIndex = 7;
            btnAnswer4_2.Text = "button4";
            btnAnswer4_2.UseVisualStyleBackColor = true;
            btnAnswer4_2.Click += btnQuestion4_2_Click;
            // 
            // tmrLevel2
            // 
            tmrLevel2.Interval = 1000;
            tmrLevel2.Tick += timer1_Tick;
            // 
            // btnExitL2
            // 
            btnExitL2.BackColor = Color.Red;
            btnExitL2.Cursor = Cursors.Hand;
            btnExitL2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExitL2.ForeColor = SystemColors.ButtonFace;
            btnExitL2.Location = new Point(704, 10);
            btnExitL2.Name = "btnExitL2";
            btnExitL2.Size = new Size(75, 56);
            btnExitL2.TabIndex = 8;
            btnExitL2.Text = "EXIT";
            btnExitL2.UseVisualStyleBackColor = false;
            btnExitL2.Click += btnLvl2Exit;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimer.ForeColor = SystemColors.ControlLightLight;
            lblTimer.Location = new Point(505, 247);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(120, 47);
            lblTimer.TabIndex = 9;
            lblTimer.Text = "label1";
            // 
            // frmLevel2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGoldenrod;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTimer);
            Controls.Add(btnExitL2);
            Controls.Add(btnAnswer4_2);
            Controls.Add(btnAnswer3_2);
            Controls.Add(btnAnswer2_2);
            Controls.Add(btnAnswer1_2);
            Controls.Add(picQuestion2);
            Controls.Add(lblTitle2);
            Controls.Add(lblLvl2Title);
            Controls.Add(lblQuestion2);
            Name = "frmLevel2";
            Text = "Form1";
            Load += frmLevel2_Load;
            ((System.ComponentModel.ISupportInitialize)picQuestion2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLvl2Title;
        private Label lblTitle2;
        private Label lblQuestion2;
        private PictureBox picQuestion2;
        private Button btnAnswer1_2;
        private Button btnAnswer2_2;
        private Button btnAnswer3_2;
        private Button btnAnswer4_2;
        private System.Windows.Forms.Timer tmrLevel2;
        private Button btnExitL2;
        private Label lblTimer;
    }
}