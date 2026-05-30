namespace LessonAPI.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Duration { get; set; } = string.Empty;

        public bool Locked { get; set; }
    }
}