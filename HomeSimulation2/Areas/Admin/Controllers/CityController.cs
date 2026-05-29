using HomeSimulation2.Areas.Admin.ViewModels.City;
using HomeSimulation2.DAL.Context;
using HomeSimulation2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation2.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin")]
    public class CityController : Controller
    {
        private readonly AppDbContext _db;
        public CityController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<City> cities = await _db.Cities.ToListAsync();
            return View(cities);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreateCityVM cityVM)
        {
            if(!ModelState.IsValid) return View(cityVM);
            City city = new City()
            {
                Name=cityVM.Name,
            };
            await _db.Cities.AddAsync(city);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult>Delete(int? id)
        {
            if (id is null) return NotFound();
            City? city = await _db.Cities.FindAsync(id);
            if (city is null) return NotFound();
            city.IsDeleted=true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            City? city = await _db.Cities.FindAsync(id);
            if(city is null) return NotFound();
            city.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult>Update(int? id)
        {
            if (id is null) return NotFound();
            City? city = await _db.Cities.FindAsync(id);
            if (city is null) return NotFound();
            UpdateCityVM cityVM = new UpdateCityVM()
            {
              Name=city.Name,
              Id=city.Id,
            };
            return View(cityVM);
        }
        [HttpPost]
        public async Task<IActionResult>Update(UpdateCityVM cityVM)
        {
            if (!ModelState.IsValid) return View(cityVM);
            City? oldCity = await _db.Cities.FindAsync(cityVM.Id);
            if (oldCity is null) return NotFound();
            oldCity.Name=cityVM.Name;
            oldCity.Id=cityVM.Id;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        


        }
    }
}
