namespace gameproject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            LevelSelectionForm levelForm = new LevelSelectionForm();
            levelForm.Show();
            this.Hide();
        }

        private void btnInstructions_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Use Arrow Keys to move your spaceship.\n" +
                "Press Spacebar to fire bullets.\n" +
                "Destroy enemies and avoid obstacles.",
                "Instructions");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
