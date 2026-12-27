namespace CollectiveMemory.Core.Entities
{
    /// <summary>
    /// The bytes of a photo, always JPEG. Kept in its own table so listing photos never loads image data.
    /// </summary>
    public class PhotoFile
    {
        public int PhotoId { get; set; }
        public Photo Photo { get; set; } = null!;

        public byte[] Thumb { get; set; } = [];
        public byte[] Large { get; set; } = [];
    }
}
