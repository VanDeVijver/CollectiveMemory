namespace CollectiveMemory.Core.Entities
{
    public class Album : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public DateOnly Date { get; set; }

        // The photographer, shown once for the whole album.
        public string? Credit { get; set; }

        // Optional: the show these photos were taken at.
        public int? ShowId { get; set; }
        public Show? Show { get; set; }

        public List<Photo> Photos { get; set; } = [];
    }
}
