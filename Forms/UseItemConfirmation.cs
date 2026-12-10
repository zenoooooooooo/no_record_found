using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace no_record_found.Forms
{
    public partial class UseItemConfirmation : Form
    {

        public UseItemConfirmation(string itemName, string itemDescription)
        {
            InitializeComponent();
            this.itemName.Text = itemName;
            this.itemDescription.Text = itemDescription;
        }

        private void btnYes_MouseEnter(object sender, EventArgs e)
        {
            btnYes.ForeColor = ColorTranslator.FromHtml("#39FF14");
        }
        private void btnNo_MouseEnter(object sender, EventArgs e)
        {
            btnNo.ForeColor = ColorTranslator.FromHtml("#39FF14");
        }
        private void btnYes_MouseLeave(object sender, EventArgs e)
        {
            btnYes.ForeColor = ColorTranslator.FromHtml("#8AAE8A");
        }
        private void btnNo_MouseLeave(object sender, EventArgs e)
        {
            btnNo.ForeColor = ColorTranslator.FromHtml("#8AAE8A");
        }


        private void btnYes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Clicked Yes");
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
