using no_record_found.Forms;

namespace no_record_found
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            GameForm gf = new GameForm();
            gf.Show();

        }

    }
}
