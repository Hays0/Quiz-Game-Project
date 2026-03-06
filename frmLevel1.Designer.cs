namespace whatgramming
{
    partial class frmLevel1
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
            lblTitleLVL1 = new Label();
            picQuestion = new PictureBox();
            btnAnswer1 = new Button();
            btnAnswer2 = new Button();
            btnAnswer3 = new Button();
            btnAnswer4 = new Button();
            lblQuestion = new Label();
            lblTitle = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)picQuestion).BeginInit();
            SuspendLayout();
            // 
            // lblTitleLVL1
            // 
            lblTitleLVL1.AutoSize = true;
            lblTitleLVL1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleLVL1.Location = new Point(34, 21);
            lblTitleLVL1.Name = "lblTitleLVL1";
            lblTitleLVL1.RightToLeft = RightToLeft.Yes;
            lblTitleLVL1.Size = new Size(156, 50);
            lblTitleLVL1.TabIndex = 16;
            lblTitleLVL1.Text = "LEVEL 1";
            lblTitleLVL1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picQuestion
            // 
            picQuestion.Location = new Point(55, 138);
            picQuestion.Name = "picQuestion";
            picQuestion.Size = new Size(176, 272);
            picQuestion.SizeMode = PictureBoxSizeMode.StretchImage;
            picQuestion.TabIndex = 18;
            picQuestion.TabStop = false;
            // 
            // btnAnswer1
            // 
            btnAnswer1.Location = new Point(273, 152);
            btnAnswer1.Name = "btnAnswer1";
            btnAnswer1.Size = new Size(177, 23);
            btnAnswer1.TabIndex = 19;
            btnAnswer1.Text = "button1";
            btnAnswer1.UseVisualStyleBackColor = true;
            btnAnswer1.Click += btnAnswer1_Click;
            // 
            // btnAnswer2
            // 
            btnAnswer2.Location = new Point(273, 203);
            btnAnswer2.Name = "btnAnswer2";
            btnAnswer2.Size = new Size(177, 23);
            btnAnswer2.TabIndex = 20;
            btnAnswer2.Text = "button2";
            btnAnswer2.UseVisualStyleBackColor = true;
            btnAnswer2.Click += btnAnswer2_Click;
            // 
            // btnAnswer3
            // 
            btnAnswer3.Location = new Point(273, 257);
            btnAnswer3.Name = "btnAnswer3";
            btnAnswer3.Size = new Size(177, 23);
            btnAnswer3.TabIndex = 21;
            btnAnswer3.Text = "button3";
            btnAnswer3.UseVisualStyleBackColor = true;
            btnAnswer3.Click += btnAnswer3_Click;
            // 
            // btnAnswer4
            // 
            btnAnswer4.Location = new Point(273, 309);
            btnAnswer4.Name = "btnAnswer4";
            btnAnswer4.Size = new Size(177, 23);
            btnAnswer4.TabIndex = 22;
            btnAnswer4.Text = "button4";
            btnAnswer4.UseVisualStyleBackColor = true;
            btnAnswer4.Click += btnAnswer4_Click;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestion.ForeColor = SystemColors.Control;
            lblQuestion.Location = new Point(55, 103);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(139, 32);
            lblQuestion.TabIndex = 23;
            lblQuestion.Text = "q_question";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.Control;
            lblTitle.Location = new Point(55, 87);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(77, 25);
            lblTitle.TabIndex = 24;
            lblTitle.Text = "q_topic";
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.Control;
            button1.Location = new Point(713, 12);
            button1.Name = "button1";
            button1.Size = new Size(75, 50);
            button1.TabIndex = 25;
            button1.Text = "EXIT";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnLvl2Exit;
            // 
            // frmLevel1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGoldenrod;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(lblTitle);
            Controls.Add(lblQuestion);
            Controls.Add(btnAnswer4);
            Controls.Add(btnAnswer3);
            Controls.Add(btnAnswer2);
            Controls.Add(btnAnswer1);
            Controls.Add(picQuestion);
            Controls.Add(lblTitleLVL1);
            Name = "frmLevel1";
            Text = "frmLevel1";
            Load += frmLevel1_Load;
            ((System.ComponentModel.ISupportInitialize)picQuestion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitleLVL1;
        private PictureBox picQuestion;
        private Button btnAnswer1;
        private Button btnAnswer2;
        private Button btnAnswer3;
        private Button btnAnswer4;
        private Label lblQuestion;
        private Label lblTitle;
        private Button button1;
    }
}