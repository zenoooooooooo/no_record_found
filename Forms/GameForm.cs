using no_record_found.Models;
using no_record_found.Database;
using no_record_found.Services;
using System.IO;
using System.Drawing;
using no_record_found.Story;
using System.Linq;

namespace no_record_found.Forms
{
    public partial class GameForm : Form
    {

        private GameStory gameStory = new GameStory();
        private InventoryService inventoryService = new InventoryService();
        private JournalService journalService = new JournalService();
        private SaveService saveService = new SaveService();
        private GameProgress gameProgress = new GameProgress();

        private List<(string speaker, string text, string portrait)> dialogueLines = new List<(string, string, string)>();

        private int currentDialogueIndex = 0;

        private Button[] optionButtons;

        private Action<int> choiceCallback;

        private void ItemButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            InventoryItem selectedItem = clickedButton.Tag as InventoryItem;

            if (selectedItem == null)
                return;

            UseItemConfirmation uic = new UseItemConfirmation(selectedItem.ItemName, selectedItem.Description);
            uic.Show();
        }

        private void dialogue_DoubleClick(object sender, EventArgs e)
        {
            proceed();
        }

        private void speaker_DoubleClick(object sender, EventArgs e)
        {
            proceed();
        }

        private void gameScreen_DoubleClick(object sender, EventArgs e)
        {
            proceed();
        }

        private void JournalEntryButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            JournalEntry selectedEntry =
                clickedButton.Tag as JournalEntry;

            if (selectedEntry == null)
                return;

            using (JournalEditorForm editor =
                new JournalEditorForm(selectedEntry))
            {
                editor.ShowDialog(this);
            }

            LoadJournal();
        }

        private void LoadInventory()
        {
            flpInventoryItems.Controls.Clear();

            List<InventoryItem> items =
                inventoryService.GetInventory();

            foreach (InventoryItem item in items)
            {
                Button itemButton = new Button();

                itemButton.Text = item.ItemName;

                itemButton.Width = 220;
                itemButton.Height = 50;

                itemButton.BackColor =
                    Color.FromArgb(25, 51, 25);

                itemButton.ForeColor =
                    Color.FromArgb(57, 255, 20);

                itemButton.FlatStyle = FlatStyle.Flat;

                itemButton.FlatAppearance.BorderColor =
                    Color.FromArgb(36, 92, 36);

                itemButton.Font =
                    new Font("Consolas", 10, FontStyle.Bold);

                itemButton.TextAlign =
                    ContentAlignment.MiddleCenter;

                itemButton.Tag = item;

                itemButton.Click += ItemButton_Click;

                flpInventoryItems.Controls.Add(itemButton);
            }

        }

        private void LoadJournal()
        {
            flpJournalEntries.Controls.Clear();

            List<JournalEntry> entries = journalService.GetEntries();

            foreach (JournalEntry entry in entries)
            {
                Button entryButton = new Button();

                entryButton.Text = entry.EntryTitle;

                entryButton.Width = 220;
                entryButton.Height = 30;

                entryButton.BackColor = Color.FromArgb(25, 51, 25);
                entryButton.ForeColor = Color.FromArgb(57, 255, 20);

                entryButton.FlatStyle = FlatStyle.Flat;
                entryButton.FlatAppearance.BorderColor =
                    Color.FromArgb(36, 92, 36);

                entryButton.Font =
                    new Font("Consolas", 10, FontStyle.Bold);

                entryButton.TextAlign = ContentAlignment.MiddleCenter;
                entryButton.Margin = new Padding(5);

                entryButton.Tag = entry;

                entryButton.Click += JournalEntryButton_Click;

                flpJournalEntries.Controls.Add(entryButton);
            }
        }


        private void ShowSection(Panel selectedPanel)
        {
            pnlInventory.Visible = false;
            pnlJournal.Visible = false;

            selectedPanel.Visible = true;
            selectedPanel.BringToFront();

            if (selectedPanel == pnlInventory)
                LoadInventory();

            if (selectedPanel == pnlJournal)
                LoadJournal();
        }


        private void LoadScene(string imagePath)
        {
            string fullPath = Path.Combine(
                Application.StartupPath,
                "Assets",
                "images",
                "scenes",
                imagePath
            );

            if (!File.Exists(fullPath))
            {
                MessageBox.Show("Scene image not found:\n" + fullPath);
                return;
            }

            Image newImage;

            using (Image loadedImage = Image.FromFile(fullPath))
            {
                newImage = new Bitmap(loadedImage);
            }

            Image oldImage = gameScreen.Image;

            gameScreen.Image = newImage;
            gameScreen.SizeMode = PictureBoxSizeMode.StretchImage;

            oldImage?.Dispose();
        }
        private void ShowDialogue(string speakerName, string dialogueText, string portraitPath)
        {
            string fullPath = Path.Combine(
                Application.StartupPath,
                "Assets",
                "images",
                "portraits",
                portraitPath
            );

            speaker.Text = speakerName;
            dialogue.Text = dialogueText;

            if (!File.Exists(fullPath))
            {
                MessageBox.Show("Portrait not found:\n" + fullPath);
                return;
            }

            Image newImage;

            using (Image loadedImage = Image.FromFile(fullPath))
            {
                newImage = new Bitmap(loadedImage);
            }

            Image oldImage = portrait.Image;

            portrait.Image = newImage;
            portrait.SizeMode = PictureBoxSizeMode.Zoom;

            oldImage?.Dispose();
        }
        public GameForm()
        {
            InitializeComponent();
            DatabaseManager.Initialize();
            optionButtons = new Button[]
            {
                option_1,
                option_2,
                option_3,
                option_4
            };

            HideOptions();
            gameProgress = saveService.LoadProgress();
            ShowSection(pnlInventory);
            LoadStoryNode("father_tomas_intro");
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            ShowSection(pnlInventory);
        }

        private void btnJournal_Click(object sender, EventArgs e)
        {
            ShowSection(pnlJournal);
        }

        private void StartDialogue(List<GameStory.DialogueLine> lines)
        {
            dialogueLines = lines.ConvertAll(line =>
                (line.Speaker, line.Text, line.Portrait));

            currentDialogueIndex = 0;

            if (dialogueLines.Count > 0)
            {
                DisplayCurrentDialogue();
            }
            else
            {
                EndDialogue();
            }
        }


        private void DisplayCurrentDialogue()
        {
            var line = dialogueLines[currentDialogueIndex];

            ShowDialogue(
                line.speaker,
                line.text,
                line.portrait
            );
        }

        private void proceed()
        {
            if (optionButtons.Any(button => button.Visible))
                return;

            currentDialogueIndex++;
            gameProgress.CurrentDialogue = currentDialogueIndex;
            gameProgress.CurrentScene = 1;

            saveService.SaveProgress(gameProgress);

            if (currentDialogueIndex < dialogueLines.Count)
            {
                DisplayCurrentDialogue();
            }
            else
            {
                EndDialogue();
            }
        }

        private void ShowOptions(string[] options, Action<int> callback)
        {
            HideOptions();

            choiceCallback = callback;

            for (int i = 0; i < options.Length && i < 4; i++)
            {
                optionButtons[i].Text = $"[{i + 1}] {options[i]}";
                optionButtons[i].Visible = true;
                optionButtons[i].Click += OptionButton_Click;
            }
        }

        private void HideOptions()
        {
            if (optionButtons == null)
                return;

            foreach (Button button in optionButtons)
            {
                button.Visible = false;
                button.Text = "";
                button.Click -= OptionButton_Click;
            }
        }

        private void OptionButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton == null)
                return;

            int selectedOption = Array.IndexOf(optionButtons, clickedButton);

            HideOptions();

            choiceCallback?.Invoke(selectedOption);
        }

        private void EndDialogue()
        {
            dialogueLines.Clear();
            currentDialogueIndex = 0;

            speaker.Text = "";
            dialogue.Text = "";
        }

        private void LoadStoryNode(string nodeID)
        {
            GameStory.StoryNode node = gameStory.GetNode(nodeID);

            if (node == null)
                return;

            LoadScene(node.SceneImage);

            StartDialogue(node.Dialogues);

            if (node.Choices != null && node.Choices.Count > 0)
            {
                ShowOptions(
                    node.Choices.ConvertAll(choice => choice.Text).ToArray(),
                    selectedOption =>
                    {
                        string nextNode = node.Choices[selectedOption].NextNode;
                        LoadStoryNode(nextNode);
                    }
                );
            }
        }


    }
}