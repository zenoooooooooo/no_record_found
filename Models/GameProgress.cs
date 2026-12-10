namespace no_record_found.Models
{
    public class GameProgress
    {
        public int ProgressID { get; set; } = 1;
        public int CurrentScene { get; set; } = 1;
        public int CurrentDialogue { get; set; } = 0;
        public bool IsCompleted { get; set; } = false;
    }
}