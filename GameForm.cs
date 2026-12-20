using System;
using EZInput;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace gameproject
{
    public partial class GameForm : Form
    {
        int bulletSpeed = 15;
        bool bulletFired = false;
        int enemySpeed = 5;
        int enemyDirection = 1;
        int score = 0;
        int enemyReappearTime = 0;
        int enemy2Speed = 4;
        int enemy2Direction = 1;
        int enemy2ReappearTime = 0;
        int stoneSpeed = 5;
        int playerHealth = 100;
        int asteroidSpeed = 7;

        int enemyBulletSpeed = 10;
        bool enemyBulletFired = false;
        int enemy2BulletSpeed = 10;
        bool enemy2BulletFired = false;
        string selectedLevel;
        public GameForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
        }
        public GameForm(string level)
        { 
            InitializeComponent();

            this.DoubleBuffered = true;

            selectedLevel = level;

            if (level == "Easy")
            {
                gameTimer.Interval = 30;
            }
            else if (level == "Medium")
            {
                gameTimer.Interval = 20;
                enemySpeed = 7;
                enemy2Speed = 6;
                enemyBulletSpeed = 12;
                enemy2BulletSpeed = 12;
                stoneSpeed = 7;
                asteroidSpeed = 9;
            }
            else if (level == "Hard")
            {
                gameTimer.Interval = 10;
                enemySpeed = 9;
                enemy2Speed = 8;
                enemyBulletSpeed = 15;
                enemy2BulletSpeed = 15;
                stoneSpeed = 9;
                asteroidSpeed = 11;
            }
            gameTimer.Start();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                if (picPlayer.Left + picPlayer.Width < this.ClientSize.Width)
                {
                    picPlayer.Left = picPlayer.Left + 25;
                }
            }

            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                if (picPlayer.Left > 0)
                {
                    picPlayer.Left = picPlayer.Left - 25;
                }
            }

            //bullet fire
            if (Keyboard.IsKeyPressed(Key.Space) && bulletFired == false)
            {
                picBullet.Left = picPlayer.Left + (picPlayer.Width / 2) - (picBullet.Width / 2);
                picBullet.Top = picPlayer.Top;
                picBullet.Visible = true;

                bulletFired = true;
            }

            // Bullet Movement
            if (bulletFired == true)
            {
                picBullet.Top = picBullet.Top - bulletSpeed;

                if (picBullet.Bottom < 0)
                {
                    picBullet.Visible = false;
                    bulletFired = false;
                }
            }
            // Enemy Movement
            if (picEnemy.Right >= this.ClientSize.Width)
            {
                enemyDirection = -1;
            }

            if (picEnemy.Left <= 0)
            {
                enemyDirection = 1;
            }

            picEnemy.Left = picEnemy.Left + (enemySpeed * enemyDirection);

            // Enemy 1 Bullet Fire
            if (enemyBulletFired == false && picEnemy.Visible == true)
            {
                picEnemyBullet.Left = picEnemy.Left + (picEnemy.Width / 2);
                picEnemyBullet.Top = picEnemy.Bottom;

                picEnemyBullet.Visible = true;
                enemyBulletFired = true;
            }
            // Enemy Bullet Movement
            if (enemyBulletFired == true)
            {
                picEnemyBullet.Top = picEnemyBullet.Top + enemyBulletSpeed;

                if (picEnemyBullet.Top > this.ClientSize.Height)
                {
                    picEnemyBullet.Visible = false;
                    enemyBulletFired = false;
                }
            }

            // Enemy Bullet Collision
            if (enemyBulletFired == true &&
                picEnemyBullet.Visible == true &&
                picEnemyBullet.Bounds.IntersectsWith(picPlayer.Bounds))
            {
                playerHealth = playerHealth - 10;

                lblHealth.Text = "Health: " + playerHealth;

                picEnemyBullet.Visible = false;
                enemyBulletFired = false;
            }
            // Bullet and Enemy Collision
            if (bulletFired == true &&
                picBullet.Visible == true &&
                picEnemy.Visible == true &&
                picBullet.Bounds.IntersectsWith(picEnemy.Bounds))
            {
                picEnemy.Visible = false;
                picBullet.Visible = false;

                bulletFired = false;

                score = score + 10;
                lblScore.Text = "Score: " + score;
            }
            // Enemy 2 Bullet Fire
            if (enemy2BulletFired == false && picEnemy2.Visible == true)
            {
                picEnemyBullet2.Left = picEnemy2.Left + (picEnemy2.Width / 2);
                picEnemyBullet2.Top = picEnemy2.Bottom;

                picEnemyBullet2.Visible = true;
                enemy2BulletFired = true;
            }

            // Enemy 2 Bullet Movement
            if (enemy2BulletFired == true)
            {
                picEnemyBullet2.Top = picEnemyBullet2.Top + enemy2BulletSpeed;

                if (picEnemyBullet2.Top > this.ClientSize.Height)
                {
                    picEnemyBullet2.Visible = false;
                    enemy2BulletFired = false;
                }
            }

            // Enemy 2 Bullet Collision
            if (enemy2BulletFired == true &&
                picEnemyBullet2.Visible == true &&
                picEnemyBullet2.Bounds.IntersectsWith(picPlayer.Bounds))
            {
                playerHealth = playerHealth - 10;

                lblHealth.Text = "Health: " + playerHealth;

                picEnemyBullet2.Visible = false;
                enemy2BulletFired = false;
            }

            // Enemy Reappear
            if (picEnemy.Visible == false)
            {
                enemyReappearTime++;

                if (enemyReappearTime >= 50)
                {
                    picEnemy.Visible = true;
                    picEnemy.Left = 360;
                    picEnemy.Top = 80;

                    enemyDirection = 1;
                    enemyReappearTime = 0;
                }
            }

            // Enemy 2 Movement
            if (picEnemy2.Right >= this.ClientSize.Width)
            {
                enemy2Direction = -1;
            }

            if (picEnemy2.Left <= 0)
            {
                enemy2Direction = 1;
            }

            picEnemy2.Left = picEnemy2.Left + (enemy2Speed * enemy2Direction);

            // gray Stone Movement
            picStone.Top = picStone.Top + stoneSpeed;
            if (picStone.Top >= this.ClientSize.Height)
            {
                picStone.Top=-picStone.Height;
            }

            // fire Movement
            picAsteroid.Top = picAsteroid.Top + asteroidSpeed;

            if (picAsteroid.Top >= this.ClientSize.Height)
            {
                picAsteroid.Top = 100;
                picAsteroid.Left = 500;
            }
            // fire Collision
            if (picPlayer.Bounds.IntersectsWith(picAsteroid.Bounds))
            {
                playerHealth = playerHealth - 10;

                lblHealth.Text = "Health: " + playerHealth;

                picAsteroid.Top = 100;
                picAsteroid.Left = 500;
            }

            // gray Stone Collision
            if (picPlayer.Bounds.IntersectsWith(picStone.Bounds))
            {
                playerHealth = playerHealth - 10;

                lblHealth.Text = "Health: " + playerHealth;

                picStone.Left = 150;
                picStone.Top = 250;
            }
            // Enemy 2 Collision
            if (bulletFired == true &&
                picBullet.Visible == true &&
                picEnemy2.Visible == true &&
                picBullet.Bounds.IntersectsWith(picEnemy2.Bounds))
            {
                picEnemy2.Visible = false;
                picBullet.Visible = false;

                bulletFired = false;

                score = score + 10;
                lblScore.Text = "Score: " + score;
            }

            // Enemy 2 Reappear
            if (picEnemy2.Visible == false)
            {
                enemy2ReappearTime++;

                if (enemy2ReappearTime >= 50)
                {
                    picEnemy2.Visible = true;
                    picEnemy2.Left = 200;
                    picEnemy2.Top = 150;

                    enemy2Direction = 1;
                    enemy2ReappearTime = 0;
                }
            }

            if (playerHealth <= 0)
            {
                gameTimer.Stop();
                EndScreen end = new EndScreen("GAME OVER", selectedLevel, score);
                end.Show();
                
                this.Hide();
            }

            // Game Win
            if (score >= 100)
            {
                gameTimer.Stop();
                EndScreen end = new EndScreen("YOU WIN", selectedLevel,score);
                end.Show();
           

                this.Hide();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
