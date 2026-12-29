namespace CollectiveMemory.Core.Entities
{
    public class Clip : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }

        // Order on the website, lowest first.
        public int Position { get; set; }

        // A YouTube link, or a direct link to an .mp4/.webm file. Empty for uploaded clips.
        public string VideoUrl { get; set; } = string.Empty;

        // True when the video was uploaded from a PC and lives in ClipFile.
        public bool HasUploadedVideo { get; set; }
        public ClipFile? VideoFile { get; set; }

        // No longer shown: every clip uses the same CMXL thumbnail (see _ClipItem.cshtml).
        public string? PosterUrl { get; set; }
    }
}
