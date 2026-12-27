using CollectiveMemory.Core.Entities;
using CollectiveMemory.Core.Services;
using CollectiveMemory.Core.Services.Interfaces;
using CollectiveMemory.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CollectiveMemory.Controllers
{
    /// <summary>Managing the photo book. Band members only; visitors use PhotosController.</summary>
    [Authorize(Roles = "Admin")]
    [Route("Admin/Albums")]
    public class AlbumsController : Controller
    {
        private readonly IAlbumService _albumService;
        private readonly IShowService _showService;

        public AlbumsController(IAlbumService albumService, IShowService showService)
        {
            _albumService = albumService;
            _showService = showService;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index() =>
            View((await _albumService.GetWithCountsAsync())
                .Select(a => AlbumCardViewModel.From(a.Album, a.PhotoCount)).ToList());

        [HttpGet("New")]
        public Task<IActionResult> New() => FormAsync(new AlbumFormViewModel());

        [HttpPost("New")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> New(AlbumFormViewModel model) => SaveAsync(null, model);

        [HttpGet("{id:int}/Edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var album = (await _albumService.GetByIdAsync(id)).Data;
            if (album is null) return NotFound();
            return await FormAsync(new AlbumFormViewModel
            {
                Id = id, Title = album.Title, Date = album.Date, Credit = album.Credit, ShowId = album.ShowId,
            });
        }

        [HttpPost("{id:int}/Edit")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Edit(int id, AlbumFormViewModel model) => SaveAsync(id, model);

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Manage(int id)
        {
            var album = await _albumService.GetWithPhotosAsync(id);
            return album is null ? NotFound() : View(album);
        }

        [HttpPost("{id:int}/Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _albumService.DeleteAsync(id);
            if (result.IsSuccess) TempData["AdminMessage"] = "Album and its photos deleted.";
            else TempData["AdminError"] = "That album could not be deleted.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("{id:int}/Upload")]
        [ValidateAntiForgeryToken]
        // Room for the photos plus the other form fields.
        [RequestSizeLimit(PhotoUpload.MaxTotalBytes + 1_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = PhotoUpload.MaxTotalBytes + 1_000_000)]
        public async Task<IActionResult> Upload(int id, List<IFormFile> photos)
        {
            if ((await _albumService.ExistsAsync(id)).Data is false) return NotFound();

            if (photos.Count is 0 or > PhotoUpload.MaxFiles)
            {
                TempData["AdminError"] = photos.Count == 0
                    ? "Choose at least one photo."
                    : $"Choose at most {PhotoUpload.MaxFiles} photos at a time.";
                return RedirectToAction(nameof(Manage), new { id });
            }

            // One at a time: a decoded photo takes far more memory than the file itself.
            var added = 0;
            var problems = new List<string>();
            foreach (var upload in photos)
            {
                if (upload.Length > PhotoUpload.MaxFileBytes)
                {
                    problems.Add($"{upload.FileName} is larger than {PhotoUpload.MaxFileBytes / 1048576} MB.");
                    continue;
                }

                using var buffer = new MemoryStream((int)upload.Length);
                await upload.CopyToAsync(buffer);
                if (PhotoImage.TryCreate(buffer.ToArray()) is not { } image)
                {
                    problems.Add($"{upload.FileName} is not a JPEG or PNG photo we can read.");
                    continue;
                }

                var result = await _albumService.AddPhotoAsync(id, image);
                if (result.IsSuccess) added++;
                else problems.Add($"{upload.FileName}: {result.ErrorMessage}");
            }

            if (added > 0) TempData["AdminMessage"] = added == 1 ? "1 photo added." : $"{added} photos added.";
            if (problems.Count > 0) TempData["AdminError"] = string.Join(" ", problems);
            return RedirectToAction(nameof(Manage), new { id });
        }

        // The actions below are called by albums.js, which updates the page itself.

        [HttpPost("{id:int}/Order")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reorder(int id, [FromForm] string ids)
        {
            var order = new List<int>();
            foreach (var part in ids.Split(','))
            {
                if (!int.TryParse(part, out var photoId)) return BadRequest();
                order.Add(photoId);
            }
            return (await _albumService.ReorderAsync(id, order)).IsSuccess ? NoContent() : StatusCode(500);
        }

        [HttpPost("Photo/{photoId:int}/Caption")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Caption(int photoId, string? caption)
        {
            if (caption?.Trim().Length > 200) return BadRequest();
            return (await _albumService.UpdateCaptionAsync(photoId, caption)).IsSuccess ? NoContent() : StatusCode(500);
        }

        [HttpPost("Photo/{photoId:int}/Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePhoto(int photoId) =>
            (await _albumService.DeletePhotoAsync(photoId)).IsSuccess ? NoContent() : StatusCode(500);

        private async Task<IActionResult> SaveAsync(int? id, AlbumFormViewModel model)
        {
            model.Id = id;
            if (!ModelState.IsValid) return await FormAsync(model);

            var album = id is null ? new Album() : (await _albumService.GetByIdAsync(id.Value)).Data;
            if (album is null) return NotFound();

            album.Title = model.Title.Trim();
            album.Date = model.Date;
            album.Credit = string.IsNullOrWhiteSpace(model.Credit) ? null : model.Credit.Trim();
            album.ShowId = model.ShowId;
            if (id is not null) album.UpdatedAt = DateTime.UtcNow;

            var result = id is null ? await _albumService.CreateAsync(album) : await _albumService.UpdateAsync(album);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, "The album could not be saved. Please try again.");
                return await FormAsync(model);
            }
            return RedirectToAction(nameof(Manage), new { id = album.Id });
        }

        private async Task<IActionResult> FormAsync(AlbumFormViewModel model)
        {
            ViewData["Shows"] = ((await _showService.GetAllAsync()).Data ?? [])
                .OrderByDescending(s => s.Date)
                .Select(s => new SelectListItem($"{s.Venue}, {s.City} · {s.Date:dd/MM/yyyy}", s.Id.ToString()))
                .ToList();
            return View("Form", model);
        }
    }
}
