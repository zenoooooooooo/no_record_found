using no_record_found.Models;
using no_record_found.Services;

namespace no_record_found.Forms
{
    public partial class JournalEditorForm : Form
    {

        private void btnSave_MouseEnter(object sender, EventArgs e)
        {
            btnSave.ForeColor = ColorTranslator.FromHtml("#39FF14");
        }
        private void btnDelete_MouseEnter(object sender, EventArgs e)
        {
            btnDelete.ForeColor = ColorTranslator.FromHtml("#39FF14");
        }
        private void btnBack_MouseEnter(object sender, EventArgs e)
        {
            btnBack.ForeColor = ColorTranslator.FromHtml("#39FF14");
        }
        private void btnSave_MouseLeave(object sender, EventArgs e)
        {
            btnSave.ForeColor = ColorTranslator.FromHtml("#8AAE8A");
        }
        private void btnDelete_MouseLeave(object sender, EventArgs e)
        {
            btnDelete.ForeColor = ColorTranslator.FromHtml("#8AAE8A");
        }
        private void btnBack_MouseLeave(object sender, EventArgs e)
        {
            btnBack.ForeColor = ColorTranslator.FromHtml("#8AAE8A");
        }

        private JournalEntry currentEntry;
        private JournalService journalService = new JournalService();

        public JournalEditorForm(JournalEntry entry)
        {
            InitializeComponent();

            currentEntry = entry;

            entryDate.Text = entry.EntryDate;
            entryTitleField.Text = entry.EntryTitle;
            entryContentField.Text = entry.EntryContent;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            currentEntry.EntryTitle = entryTitleField.Text;
            currentEntry.EntryContent = entryContentField.Text;

            journalService.UpdateEntry(currentEntry);

            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (DeleteEntryConfirmation confirmation =
                new DeleteEntryConfirmation())
            {
                if (confirmation.ShowDialog(this) == DialogResult.Yes)
                {
                    journalService.DeleteEntry(currentEntry.JournalID);

                    this.Close();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
