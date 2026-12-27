using System.ComponentModel.DataAnnotations;
using CollectiveMemory.Core.Entities;

namespace CollectiveMemory.ViewModels
{
    public class AlbumCardViewModel
    {
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string DateDisplay { get; init; } = string.Empty;
        public int PhotoCount { get; init; }

        public string CountDisplay => PhotoCount == 1 ? "1 photo" : $"{PhotoCount} photos";

        public static AlbumCardViewModel From(Album album, int photoCount) => new()
        {
            Id = album.Id,
            Title = album.Title,
            DateDisplay = AlbumFormViewModel.Format(album.Date),
            PhotoCount = photoCount,
        };
    }

    public class AlbumFormViewModel
    {
        /// <summary>Null while adding a new album.</summary>
        public int? Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, DataType(DataType.Date)]
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [StringLength(200), Display(Name = "Photographer")]
        public string? Credit { get; set; }

        [Display(Name = "Show")]
        public int? ShowId { get; set; }

        public static string Format(DateOnly date) =>
            date.ToString("d MMMM yyyy", System.Globalization.CultureInfo.InvariantCulture);
    }

    public static class PhotoUpload
    {
        public const int MaxFiles = 15;
        public const long MaxFileBytes = 10 * 1024 * 1024;
        public const long MaxTotalBytes = 60 * 1024 * 1024;
    }
}
