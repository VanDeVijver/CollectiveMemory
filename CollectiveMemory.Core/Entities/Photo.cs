namespace CollectiveMemory.Core.Entities
{
    public class Photo : BaseEntity
    {
        public int AlbumId { get; set; }
        public Album Album { get; set; } = null!;

        public string? Caption { get; set; }
        public int Position { get; set; }

        // Size of the large version, in pixels.
        public int Width { get; set; }
        public int Height { get; set; }

        public PhotoFile? File { get; set; }
    }
}
