using CollectiveMemory.Core.Services.Interfaces;
using CollectiveMemory.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CollectiveMemory.Controllers
{
    /// <summary>The public photo book.</summary>
    [Route("Photos")]
    public class PhotosController : Controller
    {
        private readonly IAlbumService _albumService;

        public PhotosController(IAlbumService albumService)
        {
            _albumService = albumService;
        }

        // Albums without photos stay hidden until the first upload.
        [HttpGet("")]
        public async Task<IActionResult> Index() =>
            View((await _albumService.GetWithCountsAsync())
                .Where(a => a.PhotoCount > 0)
                .Select(a => AlbumCardViewModel.From(a.Album, a.PhotoCount)).ToList());

        [HttpGet("Album/{id:int}")]
        public async Task<IActionResult> Album(int id)
        {
            var album = await _albumService.GetWithPhotosAsync(id);
            return album is null || album.Photos.Count == 0 ? NotFound() : View(album);
        }

        [HttpGet("{id:int}/thumb")]
        public Task<IActionResult> Thumb(int id) => Image(id, large: false);

        [HttpGet("{id:int}/large")]
        public Task<IActionResult> Large(int id) => Image(id, large: true);

        private async Task<IActionResult> Image(int id, bool large)
        {
            var jpeg = await _albumService.GetImageAsync(id, large);
            if (jpeg is null) return NotFound();

            // Photo ids are never reused, so the bytes behind a URL never change.
            Response.Headers.CacheControl = "public, max-age=604800, immutable";
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(jpeg, "image/jpeg");
        }
    }
}
