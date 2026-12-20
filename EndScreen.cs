using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace gameproject
{
    public partial class EndScreen : Form
    {
        public EndScreen()
        {
            InitializeComponent();
        }
        string selectedLevel;

        public EndScreen(string result, string level,int finalScore)
        {
            InitializeComponent();

            lblResult.Text = result;
            selectedLevel = level;
            lblFinalScore.Text = "Final Score :" + finalScore;
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm(selectedLevel);

            game.Show();
            this.Hide();
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();

            menu.Show();
            this.Hide();
        }

        private void lblFinalScore_Click(object sender, EventArgs e)
        {

        }
    }
}
