namespace gameproject
{
    partial class EndScreen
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
            lblResult = new Label();
            btnRestart = new Button();
            btnMainMenu = new Button();
            lblFinalScore = new Label();
            SuspendLayout();
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.ForeColor = Color.Yellow;
            lblResult.Location = new Point(271, 46);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(228, 48);
            lblResult.TabIndex = 0;
            lblResult.Text = "GAME OVER";
            lblResult.Click += lblResult_Click;
            // 
            // btnRestart
            // 
            btnRestart.BackColor = Color.Crimson;
            btnRestart.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRestart.ForeColor = SystemColors.ControlLight;
            btnRestart.Location = new Point(300, 210);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(200, 45);
            btnRestart.TabIndex = 1;
            btnRestart.Text = "RESTART BUTTON";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnMainMenu
            // 
            btnMainMenu.BackColor = Color.DarkCyan;
            btnMainMenu.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMainMenu.ForeColor = SystemColors.ButtonHighlight;
            btnMainMenu.Location = new Point(300, 275);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(200, 45);
            btnMainMenu.TabIndex = 2;
            btnMainMenu.Text = "Main Menu";
            btnMainMenu.UseVisualStyleBackColor = false;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // lblFinalScore
            // 
            lblFinalScore.AutoSize = true;
            lblFinalScore.FlatStyle = FlatStyle.System;
            lblFinalScore.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFinalScore.ForeColor = SystemColors.ButtonFace;
            lblFinalScore.Location = new Point(289, 126);
            lblFinalScore.Name = "lblFinalScore";
            lblFinalScore.Size = new Size(163, 48);
            lblFinalScore.TabIndex = 3;
            lblFinalScore.Text = "Score : 0";
            lblFinalScore.TextAlign = ContentAlignment.MiddleCenter;
            lblFinalScore.Click += lblFinalScore_Click;
            // 
            // EndScreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(778, 444);
            Controls.Add(lblFinalScore);
            Controls.Add(btnMainMenu);
            Controls.Add(btnRestart);
            Controls.Add(lblResult);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EndScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GAME RESULT";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResult;
        private Button btnRestart;
        private Button btnMainMenu;
        private Label lblFinalScore;
    }
}