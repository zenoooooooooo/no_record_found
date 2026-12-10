namespace no_record_found.Forms
{
    partial class GameForm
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
            pnlSidebar = new Panel();
            pnlJournal = new Panel();
            flpJournalEntries = new FlowLayoutPanel();
            label5 = new Label();
            panel6 = new Panel();
            pnlInventory = new Panel();
            panel5 = new Panel();
            label4 = new Label();
            flpInventoryItems = new FlowLayoutPanel();
            btnMainMenu = new Button();
            btnJournal = new Button();
            btnInventory = new Button();
            panel4 = new Panel();
            option_4 = new Button();
            label3 = new Label();
            option_3 = new Button();
            dialogue = new Label();
            option_2 = new Button();
            speaker = new Label();
            option_1 = new Button();
            panel3 = new Panel();
            portrait = new PictureBox();
            panel2 = new Panel();
            gameScreen = new PictureBox();
            panel1.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlJournal.SuspendLayout();
            pnlInventory.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)portrait).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gameScreen).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(pnlSidebar);
            panel1.Controls.Add(btnMainMenu);
            panel1.Controls.Add(btnJournal);
            panel1.Controls.Add(btnInventory);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1023, 731);
            panel1.TabIndex = 0;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = SystemColors.ButtonShadow;
            pnlSidebar.Controls.Add(pnlJournal);
            pnlSidebar.Controls.Add(pnlInventory);
            pnlSidebar.Location = new Point(744, 3);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(272, 524);
            pnlSidebar.TabIndex = 7;
            // 
            // pnlJournal
            // 
            pnlJournal.BackColor = Color.FromArgb(16, 24, 16);
            pnlJournal.Controls.Add(flpJournalEntries);
            pnlJournal.Controls.Add(label5);
            pnlJournal.Controls.Add(panel6);
            pnlJournal.Dock = DockStyle.Fill;
            pnlJournal.Location = new Point(0, 0);
            pnlJournal.Name = "pnlJournal";
            pnlJournal.Size = new Size(272, 524);
            pnlJournal.TabIndex = 1;
            pnlJournal.Visible = false;
            // 
            // flpJournalEntries
            // 
            flpJournalEntries.FlowDirection = FlowDirection.TopDown;
            flpJournalEntries.Location = new Point(21, 39);
            flpJournalEntries.Name = "flpJournalEntries";
            flpJournalEntries.Size = new Size(230, 464);
            flpJournalEntries.TabIndex = 6;
            flpJournalEntries.WrapContents = false;
            // 
            // label5
            // 
            label5.Font = new Font("Cascadia Mono", 12F);
            label5.ForeColor = Color.FromArgb(57, 255, 20);
            label5.Location = new Point(21, 6);
            label5.Name = "label5";
            label5.Size = new Size(230, 21);
            label5.TabIndex = 5;
            label5.Text = "[ JOURNAL ENTRIES ]";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(57, 255, 20);
            panel6.ForeColor = SystemColors.ControlLight;
            panel6.Location = new Point(21, 30);
            panel6.Name = "panel6";
            panel6.Size = new Size(230, 3);
            panel6.TabIndex = 4;
            // 
            // pnlInventory
            // 
            pnlInventory.BackColor = Color.FromArgb(16, 24, 16);
            pnlInventory.Controls.Add(panel5);
            pnlInventory.Controls.Add(label4);
            pnlInventory.Controls.Add(flpInventoryItems);
            pnlInventory.Dock = DockStyle.Fill;
            pnlInventory.Location = new Point(0, 0);
            pnlInventory.Name = "pnlInventory";
            pnlInventory.Size = new Size(272, 524);
            pnlInventory.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(57, 255, 20);
            panel5.ForeColor = SystemColors.ControlLight;
            panel5.Location = new Point(21, 30);
            panel5.Name = "panel5";
            panel5.Size = new Size(230, 3);
            panel5.TabIndex = 3;
            // 
            // label4
            // 
            label4.Font = new Font("Cascadia Mono", 12F);
            label4.ForeColor = Color.FromArgb(57, 255, 20);
            label4.Location = new Point(21, 6);
            label4.Name = "label4";
            label4.Size = new Size(230, 21);
            label4.TabIndex = 4;
            label4.Text = "[ INVENTORY ]";
            // 
            // flpInventoryItems
            // 
            flpInventoryItems.Location = new Point(21, 39);
            flpInventoryItems.Name = "flpInventoryItems";
            flpInventoryItems.Size = new Size(230, 464);
            flpInventoryItems.TabIndex = 5;
            // 
            // btnMainMenu
            // 
            btnMainMenu.FlatStyle = FlatStyle.Flat;
            btnMainMenu.Font = new Font("Cascadia Code", 12F);
            btnMainMenu.ForeColor = Color.FromArgb(57, 255, 20);
            btnMainMenu.Location = new Point(744, 668);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.RightToLeft = RightToLeft.Yes;
            btnMainMenu.Size = new Size(272, 55);
            btnMainMenu.TabIndex = 6;
            btnMainMenu.Text = "MAIN MENU";
            btnMainMenu.UseVisualStyleBackColor = true;
            // 
            // btnJournal
            // 
            btnJournal.FlatStyle = FlatStyle.Flat;
            btnJournal.Font = new Font("Cascadia Code", 12F);
            btnJournal.ForeColor = Color.FromArgb(57, 255, 20);
            btnJournal.Location = new Point(744, 601);
            btnJournal.Name = "btnJournal";
            btnJournal.Size = new Size(272, 55);
            btnJournal.TabIndex = 4;
            btnJournal.Text = "JOURNAL";
            btnJournal.UseVisualStyleBackColor = true;
            btnJournal.Click += btnJournal_Click;
            // 
            // btnInventory
            // 
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Cascadia Code", 12F);
            btnInventory.ForeColor = Color.FromArgb(57, 255, 20);
            btnInventory.Location = new Point(744, 533);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(272, 55);
            btnInventory.TabIndex = 3;
            btnInventory.Text = "INVENTORY";
            btnInventory.UseVisualStyleBackColor = true;
            btnInventory.Click += btnInventory_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(8, 13, 8);
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(option_4);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(option_3);
            panel4.Controls.Add(dialogue);
            panel4.Controls.Add(option_2);
            panel4.Controls.Add(speaker);
            panel4.Controls.Add(option_1);
            panel4.Location = new Point(202, 533);
            panel4.Name = "panel4";
            panel4.Size = new Size(536, 190);
            panel4.TabIndex = 2;
            // 
            // option_4
            // 
            option_4.BackColor = Color.FromArgb(8, 13, 8);
            option_4.FlatStyle = FlatStyle.Flat;
            option_4.Font = new Font("Cascadia Code", 10F);
            option_4.ForeColor = Color.FromArgb(57, 255, 20);
            option_4.Location = new Point(269, 148);
            option_4.Name = "option_4";
            option_4.Size = new Size(260, 30);
            option_4.TabIndex = 8;
            option_4.Text = "[4]";
            option_4.TextAlign = ContentAlignment.BottomLeft;
            option_4.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.BackColor = Color.FromArgb(8, 13, 8);
            label3.Font = new Font("Cascadia Mono", 10F);
            label3.ForeColor = Color.FromArgb(160, 255, 159);
            label3.Location = new Point(3, 86);
            label3.Name = "label3";
            label3.Size = new Size(210, 23);
            label3.TabIndex = 7;
            label3.Text = "Actions:";
            // 
            // option_3
            // 
            option_3.BackColor = Color.FromArgb(8, 13, 8);
            option_3.FlatStyle = FlatStyle.Flat;
            option_3.Font = new Font("Cascadia Code", 10F);
            option_3.ForeColor = Color.FromArgb(57, 255, 20);
            option_3.Location = new Point(3, 148);
            option_3.Name = "option_3";
            option_3.Size = new Size(260, 30);
            option_3.TabIndex = 6;
            option_3.Text = "[3]";
            option_3.TextAlign = ContentAlignment.BottomLeft;
            option_3.UseVisualStyleBackColor = false;
            // 
            // dialogue
            // 
            dialogue.BackColor = Color.FromArgb(8, 13, 8);
            dialogue.Font = new Font("Consolas", 10F);
            dialogue.ForeColor = Color.FromArgb(57, 255, 20);
            dialogue.Location = new Point(3, 33);
            dialogue.Name = "dialogue";
            dialogue.Size = new Size(526, 53);
            dialogue.TabIndex = 1;
            dialogue.Text = "Thank you for coming, detective. I understand this is an unusual request, but I assure you, the matter is important.";
            dialogue.DoubleClick += dialogue_DoubleClick;
            // 
            // option_2
            // 
            option_2.BackColor = Color.FromArgb(8, 13, 8);
            option_2.FlatStyle = FlatStyle.Flat;
            option_2.Font = new Font("Cascadia Code", 10F);
            option_2.ForeColor = Color.FromArgb(57, 255, 20);
            option_2.Location = new Point(269, 112);
            option_2.Name = "option_2";
            option_2.Size = new Size(260, 30);
            option_2.TabIndex = 5;
            option_2.Text = "[2]";
            option_2.TextAlign = ContentAlignment.MiddleLeft;
            option_2.UseVisualStyleBackColor = false;
            // 
            // speaker
            // 
            speaker.BackColor = Color.FromArgb(8, 13, 8);
            speaker.Font = new Font("Cascadia Mono", 13F);
            speaker.ForeColor = Color.FromArgb(160, 255, 159);
            speaker.Location = new Point(3, 0);
            speaker.Name = "speaker";
            speaker.Size = new Size(526, 33);
            speaker.TabIndex = 0;
            speaker.Text = "Father Tomas";
            speaker.TextAlign = ContentAlignment.MiddleLeft;
            speaker.DoubleClick += speaker_DoubleClick;
            // 
            // option_1
            // 
            option_1.BackColor = Color.FromArgb(8, 13, 8);
            option_1.FlatStyle = FlatStyle.Flat;
            option_1.Font = new Font("Cascadia Code", 10F);
            option_1.ForeColor = Color.FromArgb(57, 255, 20);
            option_1.Location = new Point(3, 112);
            option_1.Name = "option_1";
            option_1.Size = new Size(260, 30);
            option_1.TabIndex = 4;
            option_1.Text = "[1]";
            option_1.TextAlign = ContentAlignment.MiddleLeft;
            option_1.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(23, 107, 53);
            panel3.BackgroundImageLayout = ImageLayout.Center;
            panel3.Controls.Add(portrait);
            panel3.Location = new Point(6, 533);
            panel3.Name = "panel3";
            panel3.Size = new Size(190, 190);
            panel3.TabIndex = 1;
            // 
            // portrait
            // 
            portrait.BackgroundImageLayout = ImageLayout.Stretch;
            portrait.Dock = DockStyle.Fill;
            portrait.Location = new Point(0, 0);
            portrait.Name = "portrait";
            portrait.Size = new Size(190, 190);
            portrait.SizeMode = PictureBoxSizeMode.StretchImage;
            portrait.TabIndex = 2;
            portrait.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.BackgroundImageLayout = ImageLayout.None;
            panel2.Controls.Add(gameScreen);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(735, 524);
            panel2.TabIndex = 0;
            // 
            // gameScreen
            // 
            gameScreen.BackColor = Color.Black;
            gameScreen.BackgroundImageLayout = ImageLayout.Stretch;
            gameScreen.Dock = DockStyle.Fill;
            gameScreen.Location = new Point(0, 0);
            gameScreen.Name = "gameScreen";
            gameScreen.Size = new Size(735, 524);
            gameScreen.SizeMode = PictureBoxSizeMode.StretchImage;
            gameScreen.TabIndex = 0;
            gameScreen.TabStop = false;
            gameScreen.DoubleClick += gameScreen_DoubleClick;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1023, 731);
            Controls.Add(panel1);
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GameForm";
            panel1.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlJournal.ResumeLayout(false);
            pnlInventory.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)portrait).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gameScreen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox gameScreen;
        private Panel panel3;
        private PictureBox portrait;
        private Panel panel4;
        private Label speaker;
        private Button btnInventory;
        private Label dialogue;
        private Button option_3;
        private Button option_2;
        private Button option_1;
        private Button btnJournal;
        private Label label3;
        private Button btnMainMenu;
        private Button option_4;
        private Panel pnlSidebar;
        private Panel pnlInventory;
        private Panel pnlJournal;
        private Label label4;
        private Panel panel5;
        private FlowLayoutPanel flpInventoryItems;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label5;
        private Panel panel6;
        private FlowLayoutPanel flpJournalEntries;
    }
}