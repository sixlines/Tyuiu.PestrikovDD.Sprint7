namespace Tyuiu.PestrikovDD.Sprint7
{
    public partial class FormAbout_PDD : Form
    {
        public FormAbout_PDD()
        {
            InitializeComponent();
        }

        private void ButtonOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}