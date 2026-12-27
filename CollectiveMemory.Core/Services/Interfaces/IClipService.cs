using CollectiveMemory.Core.Entities;
using CollectiveMemory.Core.ResultModels;

namespace CollectiveMemory.Core.Services.Interfaces
{
    public interface IClipService : IBaseService<Clip, int>
    {
        /// <summary>The uploaded video bytes for a clip, or null if the clip has none.</summary>
        Task<ClipFile?> GetVideoFileAsync(int clipId);

        /// <summary>Puts the clips in the given order.</summary>
        Task<ResultModel<bool>> ReorderAsync(IReadOnlyList<int> clipIds);
    }
}
