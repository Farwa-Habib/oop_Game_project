using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace gameproject
{
    public partial class LevelSelectionForm : Form
    {
        public LevelSelectionForm()
        {
            InitializeComponent();
        }

        private void btnEasy_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm("Easy");
            game.Show();
            this.Hide();
        }

        private void btnMedium_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm("Medium");
            game.Show();
            this.Hide();
        }

        private void btnHard_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm("Hard");
            game.Show();
            this.Hide();
        }
    }
}
