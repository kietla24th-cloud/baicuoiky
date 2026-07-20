namespace StudySpace.Models
{
    public class Announcement
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public bool IsPinned { get; set; } = false;
        public DateTime PublishedAt { get; set; } = DateTime.Now;
    }
}
