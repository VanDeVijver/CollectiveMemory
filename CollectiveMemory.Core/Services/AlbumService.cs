using CollectiveMemory.Core.Data;
using CollectiveMemory.Core.Entities;
using CollectiveMemory.Core.ResultModels;
using CollectiveMemory.Core.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CollectiveMemory.Core.Services
{
    public class AlbumService : BaseService<Album, int>, IAlbumService
    {
        public AlbumService(ApplicationDbContext context,
            ILogger<BaseService<Album, int>> logger) : base(context, logger)
        { }

        public async Task<List<(Album Album, int PhotoCount)>> GetWithCountsAsync()
        {
            var rows = await Query()
                .OrderByDescending(a => a.Date).ThenByDescending(a => a.Id)
                .Select(a => new { Album = a, Count = a.Photos.Count })
                .ToListAsync();
            return rows.Select(r => (r.Album, r.Count)).ToList();
        }

        public Task<Album?> GetWithPhotosAsync(int id) =>
            Query().Include(a => a.Show)
                .Include(a => a.Photos.OrderBy(p => p.Position).ThenBy(p => p.Id))
                .FirstOrDefaultAsync(a => a.Id == id);

        public Task<byte[]?> GetImageAsync(int photoId, bool large)
        {
            var file = _context.PhotoFiles.Where(f => f.PhotoId == photoId);
            return (large ? file.Select(f => f.Large) : file.Select(f => f.Thumb)).FirstOrDefaultAsync();
        }

        public async Task<ResultModel<bool>> AddPhotoAsync(int albumId, PhotoImage image)
        {
            try
            {
                _context.Photos.Add(new Photo
                {
                    AlbumId = albumId,
                    Position = await NextPositionAsync(albumId),
                    Width = image.Width,
                    Height = image.Height,
                    File = new PhotoFile { Large = image.Large, Thumb = image.Thumb },
                });
                await _context.SaveChangesAsync();
                return ResultModel<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Photo could not be added to album {AlbumId}", albumId);
                return ResultModel<bool>.Fail("The photo could not be saved. Please try again.");
            }
            finally
            {
                _context.ChangeTracker.Clear();   // don't hold on to the image bytes during a multi-photo upload
            }
        }

        public async Task<ResultModel<bool>> UpdateCaptionAsync(int photoId, string? caption)
        {
            try
            {
                var photo = await _context.Photos.FindAsync(photoId);
                if (photo is null) return ResultModel<bool>.Fail("That photo no longer exists.");

                photo.Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim();
                photo.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return ResultModel<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Photo {PhotoId} could not be updated", photoId);
                return ResultModel<bool>.Fail("The caption could not be saved. Please try again.");
            }
        }

        public async Task<ResultModel<bool>> DeletePhotoAsync(int photoId)
        {
            try
            {
                // The file row goes with it (cascade in the database).
                await _context.Photos.Where(p => p.Id == photoId).ExecuteDeleteAsync();
                return ResultModel<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Photo {PhotoId} could not be deleted", photoId);
                return ResultModel<bool>.Fail("The photo could not be removed. Please try again.");
            }
        }

        public async Task<ResultModel<bool>> ReorderAsync(int albumId, IReadOnlyList<int> photoIds)
        {
            try
            {
                var rank = photoIds.Distinct().Select((id, i) => (id, i)).ToDictionary(x => x.id, x => x.i);
                var photos = await _context.Photos.Where(p => p.AlbumId == albumId).ToListAsync();

                // Photos that were added in the meantime keep their place at the end.
                var ordered = photos.OrderBy(p => rank.GetValueOrDefault(p.Id, int.MaxValue))
                    .ThenBy(p => p.Position).ThenBy(p => p.Id).ToList();
                for (var i = 0; i < ordered.Count; i++) ordered[i].Position = i + 1;

                await _context.SaveChangesAsync();
                return ResultModel<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Photos of album {AlbumId} could not be reordered", albumId);
                return ResultModel<bool>.Fail("The new order could not be saved.");
            }
        }

        private async Task<int> NextPositionAsync(int albumId) =>
            (await _context.Photos.Where(p => p.AlbumId == albumId).MaxAsync(p => (int?)p.Position) ?? 0) + 1;
    }
}
