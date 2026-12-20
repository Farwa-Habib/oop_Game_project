namespace gameproject
{
    partial class Form1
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
            lblTitle = new Label();
            btnStart = new Button();
            btnInstructions = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.PaleGreen;
            lblTitle.Location = new Point(141, 49);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(507, 65);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SPACE SHOOTER";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Orchid;
            btnStart.FlatStyle = FlatStyle.Popup;
            btnStart.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.Location = new Point(300, 190);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(245, 55);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start Game";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnInstructions
            // 
            btnInstructions.BackColor = Color.FromArgb(255, 128, 128);
            btnInstructions.FlatStyle = FlatStyle.Popup;
            btnInstructions.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInstructions.Location = new Point(300, 255);
            btnInstructions.Name = "btnInstructions";
            btnInstructions.Size = new Size(245, 55);
            btnInstructions.TabIndex = 2;
            btnInstructions.Text = "Instructions";
            btnInstructions.UseVisualStyleBackColor = false;
            btnInstructions.Click += btnInstructions_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Khaki;
            btnExit.FlatStyle = FlatStyle.Popup;
            btnExit.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(300, 320);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(245, 55);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(778, 444);
            Controls.Add(btnExit);
            Controls.Add(btnInstructions);
            Controls.Add(btnStart);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Space Shooter Game";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnStart;
        private Button btnInstructions;
        private Button btnExit;
    }
}
