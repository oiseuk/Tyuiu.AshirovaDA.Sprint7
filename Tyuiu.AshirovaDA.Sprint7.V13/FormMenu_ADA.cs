namespace Tyuiu.AshirovaDA.Sprint7.V13
{
    public partial class FormMenu_ADA : Form
    {
        public FormMenu_ADA()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonInfoMenu_ADA_Click(object sender, EventArgs e)
        {
            FormInfo_ADA formInfo = new FormInfo_ADA();
            formInfo.ShowDialog();
        }

        private void buttonOpenMenu_ADA_Click(object sender, EventArgs e)
        {
            FormTablitchka_ADA formTab = new FormTablitchka_ADA();
            formTab.Show();
            this.Hide();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
