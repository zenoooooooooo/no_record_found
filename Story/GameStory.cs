using System.Collections.Generic;

namespace no_record_found.Story
{
    public class GameStory
    {
        public Dictionary<string, StoryNode> Nodes { get; private set; }

        public GameStory()
        {
            Nodes = new Dictionary<string, StoryNode>();

            LoadStory();
        }

        private void LoadStory()
        {
            Nodes["father_tomas_intro"] = new StoryNode
            {
                NodeID = "father_tomas_intro",
                SceneImage = "chapter_1/scene_1_1.jpg",

                Dialogues = new List<DialogueLine>(),

                Choices = new List<StoryChoice>
                {
                    new StoryChoice
                    {
                        Text = "Who are you?",
                        NextNode = "who_are_you"
                    },
                    new StoryChoice
                    {
                        Text = "Why did you call me?",
                        NextNode = "why_called"
                    },
                    new StoryChoice
                    {
                        Text = "What happened here?",
                        NextNode = "what_happened"
                    }
                }
            };

            Nodes["who_are_you"] = new StoryNode
            {
                NodeID = "who_are_you",
                SceneImage = "chapter_1/scene_1_1.jpg",

                Dialogues = new List<DialogueLine>
                {
                    new DialogueLine
                    {
                        Speaker = "Detective",
                        Text = "Who are you?",
                        Portrait = "detective.png"
                    },
                    new DialogueLine
                    {
                        Speaker = "Father Tomas",
                        Text = "I am Father Tomas.",
                        Portrait = "father_tomas.png"
                    },
                    new DialogueLine
                    {
                        Speaker = "Father Tomas",
                        Text = "I have been expecting you.",
                        Portrait = "father_tomas.png"
                    }
                },
                Choices = new List<StoryChoice>()
            };

            Nodes["why_called"] = new StoryNode
            {
                NodeID = "why_called",
                SceneImage = "chapter_1/scene_1_1.jpg",

                Dialogues = new List<DialogueLine>
                {
                    new DialogueLine
                    {
                        Speaker = "Detective",
                        Text = "Why did you call me?",
                        Portrait = "detective.png"
                    },
                    new DialogueLine
                    {
                        Speaker = "Father Tomas",
                        Text = "There is something I need to tell you.",
                        Portrait = "father_tomas.png"
                    }
                },
                Choices = new List<StoryChoice>()
            };

            Nodes["what_happened"] = new StoryNode
            {
                NodeID = "what_happened",
                SceneImage = "chapter_1/scene_1_1.jpg",

                Dialogues = new List<DialogueLine>
                {
                    new DialogueLine
                    {
                        Speaker = "Detective",
                        Text = "What happened here?",
                        Portrait = "detective.png"
                    },
                    new DialogueLine
                    {
                        Speaker = "Father Tomas",
                        Text = "Something terrible happened to this family.",
                        Portrait = "father_tomas.png"
                    }
                },
                Choices = new List<StoryChoice>()
            };
        }

        public StoryNode GetNode(string nodeID)
        {
            if (Nodes.ContainsKey(nodeID))
            {
                return Nodes[nodeID];
            }

            return null;
        }

        public class DialogueLine
        {
            public string Speaker { get; set; }
            public string Text { get; set; }
            public string Portrait { get; set; }
        }

        public class StoryChoice
        {
            public string Text { get; set; }
            public string NextNode { get; set; }
        }

        public class StoryNode
        {
            public string NodeID { get; set; }
            public string SceneImage { get; set; }
            public List<DialogueLine> Dialogues { get; set; }
            public List<StoryChoice> Choices { get; set; }
        }
    }
}
