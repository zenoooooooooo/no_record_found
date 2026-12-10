namespace no_record_found.Forms
{
    partial class DeleteEntryConfirmation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnNo = new Button();
            btnYes = new Button();
            entryDate = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(8, 12, 8);
            panel1.Controls.Add(btnNo);
            panel1.Controls.Add(btnYes);
            panel1.Controls.Add(entryDate);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(467, 129);
            panel1.TabIndex = 0;
            // 
            // btnNo
            // 
            btnNo.BackColor = Color.FromArgb(16, 24, 16);
            btnNo.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 61, 24);
            btnNo.FlatStyle = FlatStyle.Flat;
            btnNo.Font = new Font("Cascadia Mono", 10F);
            btnNo.ForeColor = Color.FromArgb(138, 174, 138);
            btnNo.Location = new Point(276, 80);
            btnNo.Name = "btnNo";
            btnNo.Size = new Size(182, 30);
            btnNo.TabIndex = 10;
            btnNo.Text = "[ NO ]";
            btnNo.UseVisualStyleBackColor = false;
            btnNo.Click += btnNo_Click;
            btnNo.MouseEnter += btnNo_MouseEnter;
            btnNo.MouseLeave += btnNo_MouseLeave;
            // 
            // btnYes
            // 
            btnYes.BackColor = Color.FromArgb(16, 24, 16);
            btnYes.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 61, 24);
            btnYes.FlatStyle = FlatStyle.Flat;
            btnYes.Font = new Font("Cascadia Mono", 10F);
            btnYes.ForeColor = Color.FromArgb(138, 174, 138);
            btnYes.Location = new Point(88, 80);
            btnYes.Name = "btnYes";
            btnYes.Size = new Size(182, 30);
            btnYes.TabIndex = 9;
            btnYes.Text = "[ YES ]";
            btnYes.UseVisualStyleBackColor = false;
            btnYes.Click += btnYes_Click;
            btnYes.MouseEnter += btnYes_MouseEnter;
            btnYes.MouseLeave += btnYes_MouseLeave;
            // 
            // entryDate
            // 
            entryDate.Font = new Font("Cascadia Mono", 10F);
            entryDate.ForeColor = Color.FromArgb(138, 174, 138);
            entryDate.Location = new Point(3, 33);
            entryDate.Name = "entryDate";
            entryDate.Size = new Size(455, 44);
            entryDate.TabIndex = 5;
            entryDate.Text = "This action will permanently remove this journal entry from the database.";
            entryDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft Sans Serif", 15F);
            label1.ForeColor = Color.FromArgb(57, 255, 20);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(171, 44);
            label1.TabIndex = 3;
            label1.Text = "DELETE ENTRY?";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DeleteEntryConfirmation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(57, 255, 20);
            ClientSize = new Size(469, 131);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DeleteEntryConfirmation";
            Padding = new Padding(1);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DeleteEntryConfirmation";
            TopMost = true;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label entryDate;
        private Button btnNo;
        private Button btnYes;
    }
}