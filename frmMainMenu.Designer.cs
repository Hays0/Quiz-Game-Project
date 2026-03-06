namespace whatgramming
{
    partial class frmMainMenu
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblC = new Label();
            lblHelpText = new Label();
            lblHard = new Label();
            lblMedium = new Label();
            lblEasy = new Label();
            btnLevel3 = new Button();
            btnLevel2 = new Button();
            btnLevel1 = new Button();
            btnHelp = new Button();
            btnExit = new Button();
            lblDesc = new Label();
            lblTitle = new Label();
            I2 = new Label();
            I = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblC
            // 
            lblC.AutoSize = true;
            lblC.Font = new Font("Segoe UI", 7F);
            lblC.ImageAlign = ContentAlignment.MiddleLeft;
            lblC.Location = new Point(309, 520);
            lblC.Name = "lblC";
            lblC.Size = new Size(89, 12);
            lblC.TabIndex = 27;
            lblC.Text = "Copyright © of Pat";
            lblC.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHelpText
            // 
            lblHelpText.AutoSize = true;
            lblHelpText.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHelpText.ImageAlign = ContentAlignment.MiddleLeft;
            lblHelpText.Location = new Point(88, 389);
            lblHelpText.Name = "lblHelpText";
            lblHelpText.Size = new Size(555, 28);
            lblHelpText.TabIndex = 26;
            lblHelpText.Text = "Need more assistance? Click the help button to get more help!";
            lblHelpText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHard
            // 
            lblHard.AutoSize = true;
            lblHard.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold | FontStyle.Italic);
            lblHard.ImageAlign = ContentAlignment.MiddleLeft;
            lblHard.Location = new Point(308, 245);
            lblHard.Name = "lblHard";
            lblHard.Size = new Size(90, 28);
            lblHard.TabIndex = 24;
            lblHard.Text = "<< Hard";
            lblHard.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMedium
            // 
            lblMedium.AutoSize = true;
            lblMedium.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold | FontStyle.Italic);
            lblMedium.ImageAlign = ContentAlignment.MiddleLeft;
            lblMedium.Location = new Point(308, 190);
            lblMedium.Name = "lblMedium";
            lblMedium.Size = new Size(119, 28);
            lblMedium.TabIndex = 23;
            lblMedium.Text = "<< Medium";
            lblMedium.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEasy
            // 
            lblEasy.AutoSize = true;
            lblEasy.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold | FontStyle.Italic);
            lblEasy.ImageAlign = ContentAlignment.MiddleLeft;
            lblEasy.Location = new Point(308, 135);
            lblEasy.Name = "lblEasy";
            lblEasy.Size = new Size(84, 28);
            lblEasy.TabIndex = 22;
            lblEasy.Text = "<< Easy";
            lblEasy.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLevel3
            // 
            btnLevel3.BackColor = Color.FloralWhite;
            btnLevel3.Cursor = Cursors.Hand;
            btnLevel3.FlatAppearance.BorderColor = Color.Goldenrod;
            btnLevel3.FlatAppearance.BorderSize = 100;
            btnLevel3.FlatAppearance.CheckedBackColor = Color.Cyan;
            btnLevel3.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            btnLevel3.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnLevel3.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold);
            btnLevel3.Location = new Point(79, 238);
            btnLevel3.Name = "btnLevel3";
            btnLevel3.Size = new Size(223, 49);
            btnLevel3.TabIndex = 20;
            btnLevel3.Text = "LEVEL 3";
            btnLevel3.UseVisualStyleBackColor = false;
            // 
            // btnLevel2
            // 
            btnLevel2.BackColor = Color.FloralWhite;
            btnLevel2.Cursor = Cursors.Hand;
            btnLevel2.FlatAppearance.BorderColor = Color.Goldenrod;
            btnLevel2.FlatAppearance.BorderSize = 100;
            btnLevel2.FlatAppearance.CheckedBackColor = Color.Cyan;
            btnLevel2.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            btnLevel2.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnLevel2.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold);
            btnLevel2.Location = new Point(79, 183);
            btnLevel2.Name = "btnLevel2";
            btnLevel2.Size = new Size(223, 49);
            btnLevel2.TabIndex = 19;
            btnLevel2.Text = "LEVEL 2";
            btnLevel2.UseVisualStyleBackColor = false;
            btnLevel2.Click += btnLevel2_Click;
            // 
            // btnLevel1
            // 
            btnLevel1.BackColor = Color.FloralWhite;
            btnLevel1.Cursor = Cursors.Hand;
            btnLevel1.FlatAppearance.BorderColor = Color.Goldenrod;
            btnLevel1.FlatAppearance.BorderSize = 100;
            btnLevel1.FlatAppearance.CheckedBackColor = Color.Cyan;
            btnLevel1.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            btnLevel1.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnLevel1.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold);
            btnLevel1.Location = new Point(79, 128);
            btnLevel1.Name = "btnLevel1";
            btnLevel1.Size = new Size(223, 49);
            btnLevel1.TabIndex = 18;
            btnLevel1.Text = "LEVEL 1";
            btnLevel1.UseVisualStyleBackColor = false;
            btnLevel1.Click += btnLevel1_Click;
            // 
            // btnHelp
            // 
            btnHelp.BackColor = Color.Goldenrod;
            btnHelp.Cursor = Cursors.Hand;
            btnHelp.FlatAppearance.BorderColor = Color.White;
            btnHelp.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            btnHelp.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnHelp.Font = new Font("Segoe UI Black", 24.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHelp.Location = new Point(281, 429);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(146, 56);
            btnHelp.TabIndex = 17;
            btnHelp.Text = "HELP";
            btnHelp.UseVisualStyleBackColor = false;
            btnHelp.Click += btnHelp_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Red;
            btnExit.BackgroundImageLayout = ImageLayout.Center;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderColor = Color.White;
            btnExit.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            btnExit.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnExit.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(672, 16);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(58, 63);
            btnExit.TabIndex = 16;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDesc.ImageAlign = ContentAlignment.MiddleLeft;
            lblDesc.Location = new Point(17, 66);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(502, 28);
            lblDesc.TabIndex = 15;
            lblDesc.Text = "ENJOY 3 SETS OF LEVELS! SELECT ONE TO GET STARTED.";
            lblDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ImageAlign = ContentAlignment.MiddleLeft;
            lblTitle.Location = new Point(12, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.RightToLeft = RightToLeft.Yes;
            lblTitle.Size = new Size(490, 50);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "PATRICK'S DIFFICULT QUIZ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // I2
            // 
            I2.AutoSize = true;
            I2.Font = new Font("Segoe UI", 160F);
            I2.Location = new Point(-29, 52);
            I2.Name = "I2";
            I2.Size = new Size(176, 283);
            I2.TabIndex = 21;
            I2.Text = "I";
            // 
            // I
            // 
            I.Location = new Point(0, 0);
            I.Name = "I";
            I.Size = new Size(100, 23);
            I.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 160F);
            label1.Location = new Point(605, 52);
            label1.Name = "label1";
            label1.Size = new Size(176, 283);
            label1.TabIndex = 29;
            label1.Text = "I";
            // 
            // frmMainMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGoldenrod;
            ClientSize = new Size(739, 522);
            Controls.Add(lblC);
            Controls.Add(lblHelpText);
            Controls.Add(lblHard);
            Controls.Add(lblMedium);
            Controls.Add(lblEasy);
            Controls.Add(btnLevel3);
            Controls.Add(btnLevel2);
            Controls.Add(btnLevel1);
            Controls.Add(btnHelp);
            Controls.Add(btnExit);
            Controls.Add(lblDesc);
            Controls.Add(lblTitle);
            Controls.Add(I2);
            Controls.Add(I);
            Controls.Add(label1);
            Name = "frmMainMenu";
            Text = "Form1";
            Load += frmMainMenu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblC;
        private Label lblHelpText;
        private Label lblHard;
        private Label lblMedium;
        private Label lblEasy;
        private Button btnLevel3;
        private Button btnLevel2;
        private Button btnLevel1;
        private Button btnHelp;
        private Button btnExit;
        private Label lblDesc;
        private Label lblTitle;
        private Label I2;
        private Label I;
        private Label label1;
    }
}
