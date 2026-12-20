namespace gameproject
{
    partial class LevelSelectionForm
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
            label2 = new Label();
            btnEasy = new Button();
            btnMedium = new Button();
            btnHard = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SpringGreen;
            label2.Location = new Point(140, 58);
            label2.Name = "label2";
            label2.Size = new Size(533, 56);
            label2.TabIndex = 1;
            label2.Text = "SELECT YOUR LEVEL";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEasy
            // 
            btnEasy.BackColor = Color.FromArgb(255, 255, 128);
            btnEasy.FlatStyle = FlatStyle.Flat;
            btnEasy.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEasy.ForeColor = Color.Black;
            btnEasy.Location = new Point(300, 180);
            btnEasy.Name = "btnEasy";
            btnEasy.Size = new Size(200, 45);
            btnEasy.TabIndex = 2;
            btnEasy.Text = "EASY";
            btnEasy.UseVisualStyleBackColor = false;
            btnEasy.Click += btnEasy_Click;
            // 
            // btnMedium
            // 
            btnMedium.BackColor = Color.FromArgb(255, 128, 128);
            btnMedium.FlatStyle = FlatStyle.Flat;
            btnMedium.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedium.Location = new Point(300, 245);
            btnMedium.Name = "btnMedium";
            btnMedium.Size = new Size(200, 45);
            btnMedium.TabIndex = 3;
            btnMedium.Text = "MEDIUM";
            btnMedium.UseVisualStyleBackColor = false;
            btnMedium.Click += btnMedium_Click;
            // 
            // btnHard
            // 
            btnHard.BackColor = Color.Fuchsia;
            btnHard.FlatStyle = FlatStyle.Flat;
            btnHard.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHard.Location = new Point(300, 310);
            btnHard.Name = "btnHard";
            btnHard.Size = new Size(200, 45);
            btnHard.TabIndex = 4;
            btnHard.Text = "HARD";
            btnHard.UseVisualStyleBackColor = false;
            btnHard.Click += btnHard_Click;
            // 
            // LevelSelectionForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(778, 444);
            Controls.Add(btnHard);
            Controls.Add(btnMedium);
            Controls.Add(btnEasy);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "LevelSelectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SELECT LEVEL";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Button btnEasy;
        private Button btnMedium;
        private Button btnHard;
    }
}