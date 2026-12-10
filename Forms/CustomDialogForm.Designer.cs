namespace no_record_found.Forms
{
    partial class CustomDialogForm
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
            btnProceed = new Button();
            description = new Label();
            title = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(8, 12, 8);
            panel1.Controls.Add(btnProceed);
            panel1.Controls.Add(description);
            panel1.Controls.Add(title);
            panel1.Dock = DockStyle.Fill;
            panel1.Enabled = false;
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(495, 130);
            panel1.TabIndex = 1;
            // 
            // btnProceed
            // 
            btnProceed.BackColor = Color.FromArgb(16, 24, 16);
            btnProceed.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 61, 24);
            btnProceed.FlatStyle = FlatStyle.Flat;
            btnProceed.Font = new Font("Cascadia Mono", 10F);
            btnProceed.ForeColor = Color.FromArgb(138, 174, 138);
            btnProceed.Location = new Point(297, 80);
            btnProceed.Name = "btnProceed";
            btnProceed.Size = new Size(182, 30);
            btnProceed.TabIndex = 10;
            btnProceed.Text = "[ PROCEED ]";
            btnProceed.UseVisualStyleBackColor = false;
            btnProceed.Click += btnProceed_Click;
            btnProceed.MouseEnter += btnProceed_MouseEnter;
            btnProceed.MouseLeave += btnProceed_MouseLeave;
            // 
            // description
            // 
            description.Font = new Font("Cascadia Mono", 10F);
            description.ForeColor = Color.FromArgb(138, 174, 138);
            description.Location = new Point(3, 33);
            description.Name = "description";
            description.Size = new Size(491, 44);
            description.TabIndex = 5;
            description.Text = "PROMPT DESCRIPTION";
            description.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // title
            // 
            title.Font = new Font("Cascadia Mono", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            title.ForeColor = Color.FromArgb(57, 255, 20);
            title.Location = new Point(0, 0);
            title.Name = "title";
            title.Size = new Size(497, 44);
            title.TabIndex = 3;
            title.Text = "PROMPT TITLE";
            title.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // CustomDialogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(57, 255, 20);
            ClientSize = new Size(497, 132);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CustomDialogForm";
            Padding = new Padding(1);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CustomDialogForm";
            TopMost = true;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnProceed;
        private Label description;
        private Label title;
    }
}