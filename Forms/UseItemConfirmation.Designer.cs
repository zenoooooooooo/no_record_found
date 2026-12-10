namespace no_record_found.Forms
{
    partial class UseItemConfirmation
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
            Panel panel1;
            btnNo = new Button();
            btnYes = new Button();
            panel3 = new Panel();
            itemDescription = new Label();
            itemName = new Label();
            label3 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(8, 12, 8);
            panel1.Controls.Add(btnNo);
            panel1.Controls.Add(btnYes);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(428, 226);
            panel1.TabIndex = 0;
            // 
            // btnNo
            // 
            btnNo.BackColor = Color.FromArgb(16, 24, 16);
            btnNo.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 61, 24);
            btnNo.FlatStyle = FlatStyle.Flat;
            btnNo.Font = new Font("Cascadia Mono", 12F);
            btnNo.ForeColor = Color.FromArgb(138, 174, 138);
            btnNo.Location = new Point(220, 172);
            btnNo.Name = "btnNo";
            btnNo.Size = new Size(194, 39);
            btnNo.TabIndex = 6;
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
            btnYes.Font = new Font("Cascadia Mono", 12F);
            btnYes.ForeColor = Color.FromArgb(138, 174, 138);
            btnYes.Location = new Point(12, 172);
            btnYes.Name = "btnYes";
            btnYes.Size = new Size(194, 39);
            btnYes.TabIndex = 5;
            btnYes.Text = "[ YES ]";
            btnYes.UseVisualStyleBackColor = false;
            btnYes.Click += btnYes_Click;
            btnYes.MouseEnter += btnYes_MouseEnter;
            btnYes.MouseLeave += btnYes_MouseEnter;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(16, 24, 16);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(itemDescription);
            panel3.Controls.Add(itemName);
            panel3.ForeColor = Color.FromArgb(57, 255, 20);
            panel3.Location = new Point(12, 79);
            panel3.Name = "panel3";
            panel3.Size = new Size(402, 87);
            panel3.TabIndex = 4;
            // 
            // itemDescription
            // 
            itemDescription.Font = new Font("Cascadia Mono", 10F);
            itemDescription.ForeColor = Color.FromArgb(138, 174, 138);
            itemDescription.Location = new Point(6, 33);
            itemDescription.Name = "itemDescription";
            itemDescription.Size = new Size(393, 45);
            itemDescription.TabIndex = 5;
            itemDescription.Text = "Item Description";
            itemDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // itemName
            // 
            itemName.Font = new Font("Cascadia Mono", 12F);
            itemName.ForeColor = Color.FromArgb(57, 255, 20);
            itemName.Location = new Point(3, 10);
            itemName.Name = "itemName";
            itemName.Size = new Size(396, 23);
            itemName.TabIndex = 5;
            itemName.Text = "Item Name";
            itemName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Cascadia Mono", 12F);
            label3.ForeColor = Color.FromArgb(138, 174, 138);
            label3.Location = new Point(12, 55);
            label3.Name = "label3";
            label3.Size = new Size(127, 21);
            label3.TabIndex = 3;
            label3.Text = "SELECTED ITEM";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cascadia Mono", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(57, 255, 20);
            label1.Location = new Point(12, 10);
            label1.Name = "label1";
            label1.Size = new Size(159, 35);
            label1.TabIndex = 1;
            label1.Text = "USE ITEM?";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UseItemConfirmation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(57, 255, 20);
            ClientSize = new Size(430, 228);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UseItemConfirmation";
            Padding = new Padding(1);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel3;
        private Label label3;
        private Label itemDescription;
        private Label itemName;
        private Button btnNo;
        private Button btnYes;
    }
}