namespace whatgramming
{
    partial class frmHelp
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
            lblTitleHelp = new Label();
            lblHelpDesc = new Label();
            btnExitHelp = new Button();
            lblHelpText = new Label();
            lblHelpText2 = new Label();
            lblHelpText3 = new Label();
            lblHelpHeading = new Label();
            btnLvl1Help = new Button();
            btnLvl2Help = new Button();
            btnLvl3Help = new Button();
            SuspendLayout();
            // 
            // lblTitleHelp
            // 
            lblTitleHelp.AutoSize = true;
            lblTitleHelp.Font = new Font("Segoe UI", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleHelp.ForeColor = SystemColors.ControlLight;
            lblTitleHelp.Location = new Point(12, 23);
            lblTitleHelp.Name = "lblTitleHelp";
            lblTitleHelp.Size = new Size(287, 128);
            lblTitleHelp.TabIndex = 0;
            lblTitleHelp.Text = "HELP";
            lblTitleHelp.Click += label1_Click;
            // 
            // lblHelpDesc
            // 
            lblHelpDesc.AutoSize = true;
            lblHelpDesc.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHelpDesc.ForeColor = SystemColors.ControlLight;
            lblHelpDesc.Location = new Point(37, 130);
            lblHelpDesc.Name = "lblHelpDesc";
            lblHelpDesc.Size = new Size(619, 32);
            lblHelpDesc.TabIndex = 1;
            lblHelpDesc.Text = "Here you can find all the information about the quiz.";
            lblHelpDesc.Click += label1_Click_1;
            // 
            // btnExitHelp
            // 
            btnExitHelp.BackColor = Color.Red;
            btnExitHelp.Cursor = Cursors.Hand;
            btnExitHelp.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExitHelp.ForeColor = SystemColors.Control;
            btnExitHelp.Location = new Point(660, 12);
            btnExitHelp.Name = "btnExitHelp";
            btnExitHelp.Size = new Size(99, 64);
            btnExitHelp.TabIndex = 2;
            btnExitHelp.Text = "BACK";
            btnExitHelp.UseVisualStyleBackColor = false;
            btnExitHelp.Click += btnExitHelp_Click;
            // 
            // lblHelpText
            // 
            lblHelpText.AutoSize = true;
            lblHelpText.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHelpText.ForeColor = SystemColors.ControlLight;
            lblHelpText.Location = new Point(37, 228);
            lblHelpText.Name = "lblHelpText";
            lblHelpText.Size = new Size(221, 17);
            lblHelpText.TabIndex = 3;
            lblHelpText.Text = "Level 1 = Easy Question, No timer.";
            // 
            // lblHelpText2
            // 
            lblHelpText2.AutoSize = true;
            lblHelpText2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHelpText2.ForeColor = SystemColors.ControlLight;
            lblHelpText2.Location = new Point(37, 267);
            lblHelpText2.Name = "lblHelpText2";
            lblHelpText2.Size = new Size(253, 17);
            lblHelpText2.TabIndex = 4;
            lblHelpText2.Text = "Level 2 = Medium Questions, 30s timer.";
            // 
            // lblHelpText3
            // 
            lblHelpText3.AutoSize = true;
            lblHelpText3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHelpText3.ForeColor = Color.White;
            lblHelpText3.Location = new Point(37, 309);
            lblHelpText3.Name = "lblHelpText3";
            lblHelpText3.Size = new Size(232, 17);
            lblHelpText3.TabIndex = 5;
            lblHelpText3.Text = "Level 3 = Hard Questions, 15s timer.";
            // 
            // lblHelpHeading
            // 
            lblHelpHeading.AutoSize = true;
            lblHelpHeading.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblHelpHeading.ForeColor = SystemColors.ControlLightLight;
            lblHelpHeading.Location = new Point(33, 195);
            lblHelpHeading.Name = "lblHelpHeading";
            lblHelpHeading.Size = new Size(201, 32);
            lblHelpHeading.TabIndex = 6;
            lblHelpHeading.Text = "Levels Available.";
            lblHelpHeading.Click += label5_Click;
            // 
            // btnLvl1Help
            // 
            btnLvl1Help.BackColor = Color.White;
            btnLvl1Help.Cursor = Cursors.Hand;
            btnLvl1Help.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLvl1Help.Location = new Point(297, 227);
            btnLvl1Help.Name = "btnLvl1Help";
            btnLvl1Help.Size = new Size(99, 21);
            btnLvl1Help.TabIndex = 7;
            btnLvl1Help.Text = "GO TO LEVEL 1";
            btnLvl1Help.UseVisualStyleBackColor = false;
            btnLvl1Help.Click += button1_Click;
            // 
            // btnLvl2Help
            // 
            btnLvl2Help.BackColor = Color.White;
            btnLvl2Help.Cursor = Cursors.Hand;
            btnLvl2Help.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLvl2Help.Location = new Point(297, 266);
            btnLvl2Help.Name = "btnLvl2Help";
            btnLvl2Help.Size = new Size(99, 21);
            btnLvl2Help.TabIndex = 8;
            btnLvl2Help.Text = "GO TO LEVEL 2";
            btnLvl2Help.UseVisualStyleBackColor = false;
            btnLvl2Help.Click += btnLvl2Help_Click;
            // 
            // btnLvl3Help
            // 
            btnLvl3Help.BackColor = Color.White;
            btnLvl3Help.Cursor = Cursors.Hand;
            btnLvl3Help.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLvl3Help.Location = new Point(297, 308);
            btnLvl3Help.Name = "btnLvl3Help";
            btnLvl3Help.Size = new Size(99, 21);
            btnLvl3Help.TabIndex = 9;
            btnLvl3Help.Text = "GO TO LEVEL 3";
            btnLvl3Help.UseVisualStyleBackColor = false;
            btnLvl3Help.Click += btnLvl3Help_Click;
            // 
            // frmHelp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(771, 542);
            Controls.Add(btnLvl3Help);
            Controls.Add(btnLvl2Help);
            Controls.Add(btnLvl1Help);
            Controls.Add(lblHelpHeading);
            Controls.Add(lblHelpText3);
            Controls.Add(lblHelpText2);
            Controls.Add(lblHelpText);
            Controls.Add(btnExitHelp);
            Controls.Add(lblHelpDesc);
            Controls.Add(lblTitleHelp);
            Name = "frmHelp";
            Text = "frmHelp";
            Load += frmHelp_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitleHelp;
        private Label lblHelpDesc;
        private Button btnExitHelp;
        private Label lblHelpText;
        private Label lblHelpText2;
        private Label lblHelpText3;
        private Label lblHelpHeading;
        private Button btnLvl1Help;
        private Button btnLvl2Help;
        private Button btnLvl3Help;
    }
}