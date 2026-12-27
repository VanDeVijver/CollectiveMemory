using CollectiveMemory.Core.Data;
using CollectiveMemory.Core.Entities;
using CollectiveMemory.Core.ResultModels;
using CollectiveMemory.Core.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CollectiveMemory.Core.Services
{
    public class ClipService : BaseService<Clip, int>, IClipService
    {
        public ClipService(ApplicationDbContext context,
            ILogger<BaseService<Clip, int>> logger) : base(context, logger)
        { }

        public Task<ClipFile?> GetVideoFileAsync(int clipId) =>
            _context.ClipFiles.AsNoTracking().FirstOrDefaultAsync(f => f.ClipId == clipId);

        /// <summary>A new clip goes in front of the others.</summary>
        public override async Task<ResultModel<Clip>> CreateAsync(Clip clip)
        {
            clip.Position = (await _dbSet.MinAsync(c => (int?)c.Position) ?? 1) - 1;
            return await base.CreateAsync(clip);
        }

        public async Task<ResultModel<bool>> ReorderAsync(IReadOnlyList<int> clipIds)
        {
            try
            {
                var rank = clipIds.Distinct().Select((id, i) => (id, i)).ToDictionary(x => x.id, x => x.i);
                var clips = await _dbSet.ToListAsync();

                // Clips that were added in the meantime stay in front, where new clips go.
                var ordered = clips.OrderBy(c => rank.GetValueOrDefault(c.Id, -1))
                    .ThenBy(c => c.Position).ThenBy(c => c.Id).ToList();
                for (var i = 0; i < ordered.Count; i++) ordered[i].Position = i + 1;

                await _context.SaveChangesAsync();
                return ResultModel<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Clips could not be reordered");
                return ResultModel<bool>.Fail("The new order could not be saved.");
            }
        }
    }
}
