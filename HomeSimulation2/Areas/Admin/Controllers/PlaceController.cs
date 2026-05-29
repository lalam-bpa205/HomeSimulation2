using HomeSimulation2.Areas.Admin.ViewModels.Place;
using HomeSimulation2.DAL.Context;
using HomeSimulation2.Models;
using HomeSimulation2.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation2.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PlaceController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public PlaceController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Place>places=await _db.Places
                .Include(p=>p.City)
                .ToListAsync();
            return View(places);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Cities=await _db.Cities.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreatePlaceVM placeVM)
        {
            ViewBag.Cities = await _db.Cities.ToListAsync();
            if (placeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (!placeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (placeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB");
                return View();
            }

            if (!ModelState.IsValid) return View(placeVM);
            Place place = new Place()
            {
                Name=placeVM.Name,
                FullAdress=placeVM.FullAdress,
                CityId=placeVM.CityId,
                ImageUrl=placeVM.ImageFile.SaveImage(_env,"uploads/places")
            };
            await _db.Places.AddAsync(place);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            Place? place = await _db.Places.FindAsync(id);
            if (place is null) return NotFound();
            place.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            Place? place = await _db.Places.FindAsync(id);
            if (place is null) return NotFound();
            place.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            ViewBag.Cities = await _db.Cities.ToListAsync();
            if (id is null) return NotFound();
            Place? place = await _db.Places
                .Include(p => p.City)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (place is null) return NotFound();
            UpdatePlaceVM placeVM = new UpdatePlaceVM()
            {
                Name = place.Name,
                FullAdress = place.FullAdress,
                CityId = place.CityId,
                ImageUrl = place.ImageUrl,
            };
            return View(placeVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePlaceVM placeVM)
        {
            ViewBag.Cities = await _db.Cities.ToListAsync();
            if (placeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (!placeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (placeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB");
                return View();
            }

            if (!ModelState.IsValid) return View(placeVM);
            Place? oldPlace = await _db.Places
                .Include(p => p.City)
                .FirstOrDefaultAsync(p => p.Id == placeVM.Id);
            if (oldPlace is null) return NotFound();
            oldPlace.Name = placeVM.Name;
            oldPlace.FullAdress = placeVM.FullAdress;
            oldPlace.CityId = placeVM.CityId;
            if (placeVM.ImageUrl != null)
            {
                oldPlace.ImageUrl = placeVM.ImageFile.SaveImage(_env,"uploads/places");
            }
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
