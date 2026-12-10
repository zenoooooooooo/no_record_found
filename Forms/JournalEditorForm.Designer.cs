namespace no_record_found.Forms
{
    partial class JournalEditorForm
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
            btnDelete = new Button();
            btnBack = new Button();
            btnSave = new Button();
            panel2 = new Panel();
            panel3 = new Panel();
            entryContentField = new RichTextBox();
            entryTitleField = new TextBox();
            entryDate = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(8, 12, 8);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(entryDate);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(529, 278);
            panel1.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(16, 24, 16);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 61, 24);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Cascadia Mono", 12F);
            btnDelete.ForeColor = Color.FromArgb(138, 174, 138);
            btnDelete.Location = new Point(215, 229);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(194, 39);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "[ DELETE ]";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            btnDelete.MouseEnter += btnDelete_MouseEnter;
            btnDelete.MouseLeave += btnDelete_MouseLeave;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(16, 24, 16);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 61, 24);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Cascadia Mono", 12F);
            btnBack.ForeColor = Color.FromArgb(138, 174, 138);
            btnBack.Location = new Point(415, 229);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(89, 39);
            btnBack.TabIndex = 7;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            btnBack.MouseEnter += btnBack_MouseEnter;
            btnBack.MouseLeave += btnBack_MouseLeave;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(16, 24, 16);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 61, 24);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Cascadia Mono", 12F);
            btnSave.ForeColor = Color.FromArgb(138, 174, 138);
            btnSave.Location = new Point(15, 229);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(194, 39);
            btnSave.TabIndex = 6;
            btnSave.Text = "[ SAVE ]";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            btnSave.MouseEnter += btnSave_MouseEnter;
            btnSave.MouseLeave += btnSave_MouseLeave;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(57, 255, 20);
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(15, 81);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(1);
            panel2.Size = new Size(490, 142);
            panel2.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(8, 12, 8);
            panel3.Controls.Add(entryContentField);
            panel3.Controls.Add(entryTitleField);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(1, 1);
            panel3.Name = "panel3";
            panel3.Size = new Size(488, 140);
            panel3.TabIndex = 0;
            // 
            // entryContentField
            // 
            entryContentField.BackColor = Color.FromArgb(8, 12, 8);
            entryContentField.BorderStyle = BorderStyle.None;
            entryContentField.Font = new Font("Cascadia Mono", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            entryContentField.ForeColor = Color.FromArgb(138, 174, 138);
            entryContentField.Location = new Point(3, 28);
            entryContentField.Name = "entryContentField";
            entryContentField.ScrollBars = RichTextBoxScrollBars.Vertical;
            entryContentField.Size = new Size(482, 109);
            entryContentField.TabIndex = 1;
            entryContentField.Text = "Journal entry here";
            // 
            // entryTitleField
            // 
            entryTitleField.BackColor = Color.FromArgb(8, 12, 8);
            entryTitleField.BorderStyle = BorderStyle.None;
            entryTitleField.Font = new Font("Cascadia Mono SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            entryTitleField.ForeColor = Color.FromArgb(57, 255, 20);
            entryTitleField.Location = new Point(3, 3);
            entryTitleField.Name = "entryTitleField";
            entryTitleField.Size = new Size(482, 19);
            entryTitleField.TabIndex = 0;
            entryTitleField.Text = "Title here";
            // 
            // entryDate
            // 
            entryDate.Font = new Font("Cascadia Mono", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            entryDate.ForeColor = Color.FromArgb(138, 174, 138);
            entryDate.Location = new Point(15, 57);
            entryDate.Name = "entryDate";
            entryDate.Size = new Size(490, 21);
            entryDate.TabIndex = 4;
            entryDate.Text = "December 11, 1986 - 11:30 AM";
            entryDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Font = new Font("Cascadia Mono", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(57, 255, 20);
            label1.Location = new Point(15, 11);
            label1.Name = "label1";
            label1.Size = new Size(224, 35);
            label1.TabIndex = 2;
            label1.Text = "JOURNAL ENTRY";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // JournalEditorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(57, 255, 20);
            ClientSize = new Size(531, 280);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "JournalEditorForm";
            Padding = new Padding(1);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JournalEditorForm";
            TopMost = true;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label entryDate;
        private Panel panel2;
        private Panel panel3;
        private Button btnDelete;
        private Button btnBack;
        private Button btnSave;
        private TextBox entryTitleField;
        private RichTextBox entryContentField;
    }
}