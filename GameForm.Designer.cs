namespace gameproject
{
    partial class GameForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameForm));
            lblScore = new Label();
            lblHealth = new Label();
            picPlayer = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            picBullet = new PictureBox();
            picEnemy = new PictureBox();
            picEnemy2 = new PictureBox();
            picStone = new PictureBox();
            picAsteroid = new PictureBox();
            picEnemyBullet = new PictureBox();
            picEnemyBullet2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picPlayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBullet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStone).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAsteroid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyBullet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyBullet2).BeginInit();
            SuspendLayout();
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(34, 26);
            lblScore.Margin = new Padding(5, 0, 5, 0);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(136, 33);
            lblScore.TabIndex = 0;
            lblScore.Text = "Score : 0";
            lblScore.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblHealth
            // 
            lblHealth.AutoSize = true;
            lblHealth.Location = new Point(620, 20);
            lblHealth.Name = "lblHealth";
            lblHealth.Size = new Size(175, 33);
            lblHealth.TabIndex = 1;
            lblHealth.Text = "Health : 100";
            lblHealth.Click += label2_Click;
            // 
            // picPlayer
            // 
            picPlayer.BackColor = Color.Transparent;
            picPlayer.Image = (Image)resources.GetObject("picPlayer.Image");
            picPlayer.Location = new Point(360, 447);
            picPlayer.Name = "picPlayer";
            picPlayer.Size = new Size(129, 113);
            picPlayer.SizeMode = PictureBoxSizeMode.Zoom;
            picPlayer.TabIndex = 2;
            picPlayer.TabStop = false;
            // 
            // gameTimer
            // 
            gameTimer.Interval = 20;
            gameTimer.Tick += gameTimer_Tick;
            // 
            // picBullet
            // 
            picBullet.BackColor = Color.Transparent;
            picBullet.Image = (Image)resources.GetObject("picBullet.Image");
            picBullet.Location = new Point(43, 283);
            picBullet.Name = "picBullet";
            picBullet.Size = new Size(36, 88);
            picBullet.SizeMode = PictureBoxSizeMode.Zoom;
            picBullet.TabIndex = 3;
            picBullet.TabStop = false;
            picBullet.Visible = false;
            // 
            // picEnemy
            // 
            picEnemy.BackColor = Color.Transparent;
            picEnemy.Image = (Image)resources.GetObject("picEnemy.Image");
            picEnemy.Location = new Point(360, 87);
            picEnemy.Name = "picEnemy";
            picEnemy.Size = new Size(60, 53);
            picEnemy.SizeMode = PictureBoxSizeMode.Zoom;
            picEnemy.TabIndex = 4;
            picEnemy.TabStop = false;
            // 
            // picEnemy2
            // 
            picEnemy2.BackColor = Color.Transparent;
            picEnemy2.Image = (Image)resources.GetObject("picEnemy2.Image");
            picEnemy2.Location = new Point(200, 150);
            picEnemy2.Name = "picEnemy2";
            picEnemy2.Size = new Size(60, 60);
            picEnemy2.SizeMode = PictureBoxSizeMode.Zoom;
            picEnemy2.TabIndex = 5;
            picEnemy2.TabStop = false;
            // 
            // picStone
            // 
            picStone.BackColor = Color.Transparent;
            picStone.Image = (Image)resources.GetObject("picStone.Image");
            picStone.Location = new Point(150, 250);
            picStone.Name = "picStone";
            picStone.Size = new Size(50, 50);
            picStone.SizeMode = PictureBoxSizeMode.StretchImage;
            picStone.TabIndex = 6;
            picStone.TabStop = false;
            // 
            // picAsteroid
            // 
            picAsteroid.BackColor = Color.Transparent;
            picAsteroid.Image = (Image)resources.GetObject("picAsteroid.Image");
            picAsteroid.Location = new Point(500, 100);
            picAsteroid.Name = "picAsteroid";
            picAsteroid.Size = new Size(50, 50);
            picAsteroid.SizeMode = PictureBoxSizeMode.StretchImage;
            picAsteroid.TabIndex = 7;
            picAsteroid.TabStop = false;
            // 
            // picEnemyBullet
            // 
            picEnemyBullet.BackColor = Color.Red;
            picEnemyBullet.Location = new Point(385, 150);
            picEnemyBullet.Name = "picEnemyBullet";
            picEnemyBullet.Size = new Size(10, 20);
            picEnemyBullet.SizeMode = PictureBoxSizeMode.StretchImage;
            picEnemyBullet.TabIndex = 8;
            picEnemyBullet.TabStop = false;
            picEnemyBullet.Visible = false;
            // 
            // picEnemyBullet2
            // 
            picEnemyBullet2.BackColor = Color.FromArgb(0, 192, 0);
            picEnemyBullet2.Location = new Point(225, 180);
            picEnemyBullet2.Name = "picEnemyBullet2";
            picEnemyBullet2.Size = new Size(10, 20);
            picEnemyBullet2.SizeMode = PictureBoxSizeMode.StretchImage;
            picEnemyBullet2.TabIndex = 9;
            picEnemyBullet2.TabStop = false;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(17F, 33F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1323, 718);
            Controls.Add(picEnemyBullet2);
            Controls.Add(picEnemyBullet);
            Controls.Add(picAsteroid);
            Controls.Add(picStone);
            Controls.Add(picEnemy2);
            Controls.Add(picEnemy);
            Controls.Add(picBullet);
            Controls.Add(picPlayer);
            Controls.Add(lblHealth);
            Controls.Add(lblScore);
            Font = new Font("Arial", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Location = new Point(20, 20);
            Margin = new Padding(5, 4, 5, 4);
            MaximizeBox = false;
            Name = "GameForm";
            Opacity = 0.9D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "s";
            ((System.ComponentModel.ISupportInitialize)picPlayer).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBullet).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStone).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAsteroid).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyBullet).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyBullet2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblScore;
        private Label lblHealth;
        private PictureBox picPlayer;
        private System.Windows.Forms.Timer gameTimer;
        private PictureBox picBullet;
        private PictureBox picEnemy;
        private PictureBox picEnemy2;
        private PictureBox picStone;
        private PictureBox picAsteroid;
        private PictureBox picEnemyBullet;
        private PictureBox picEnemyBullet2;
    }
}