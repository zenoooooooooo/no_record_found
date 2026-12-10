namespace no_record_found.Forms
{
    public partial class CustomDialogForm : Form
    {
        public CustomDialogForm(string title, string descrption)
        {
            InitializeComponent();
            this.title.Text = title;
            this.description.Text = descrption;
        }
        private void btnProceed_MouseEnter(object sender, EventArgs e)
        {
            btnProceed.ForeColor = ColorTranslator.FromHtml("#39FF14");
        }
        private void btnProceed_MouseLeave(object sender, EventArgs e)
        {
            btnProceed.ForeColor = ColorTranslator.FromHtml("#8AAE8A");
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
