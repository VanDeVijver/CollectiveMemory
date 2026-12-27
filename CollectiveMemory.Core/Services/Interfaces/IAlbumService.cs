using CollectiveMemory.Core.Entities;
using CollectiveMemory.Core.ResultModels;

namespace CollectiveMemory.Core.Services.Interfaces
{
    /// <summary>The photo book: albums and the photos in them.</summary>
    public interface IAlbumService : IBaseService<Album, int>
    {
        /// <summary>Every album with its number of photos, newest first.</summary>
        Task<List<(Album Album, int PhotoCount)>> GetWithCountsAsync();

        /// <summary>One album with its show and its photos in order (without image data), or null.</summary>
        Task<Album?> GetWithPhotosAsync(int id);

        /// <summary>The JPEG bytes of a photo, or null if it doesn't exist.</summary>
        Task<byte[]?> GetImageAsync(int photoId, bool large);

        /// <summary>Adds a photo at the end of the album.</summary>
        Task<ResultModel<bool>> AddPhotoAsync(int albumId, PhotoImage image);

        Task<ResultModel<bool>> UpdateCaptionAsync(int photoId, string? caption);

        Task<ResultModel<bool>> DeletePhotoAsync(int photoId);

        /// <summary>Puts the album's photos in the order of the given ids.</summary>
        Task<ResultModel<bool>> ReorderAsync(int albumId, IReadOnlyList<int> photoIds);
    }
}
