using Cinema.DataAccess;
using Cinema.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        ApplicationDbContext _context = new();
        public IActionResult Index()
        {
            var cinemaName = _context.CinemaNames.AsNoTracking().AsQueryable();
            return View(cinemaName.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CinemaName cinemaName, IFormFile Image)
        {
            #region CreateImage
            if(Image is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\CinemaImage", fileName);

                using(var stream = System.IO.File.Create(filePath))
                {
                    Image.CopyTo(stream);
                }
                cinemaName.Img = fileName;
            }
            #endregion

            _context.CinemaNames.Add(cinemaName);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cinemaName = _context.CinemaNames.Find(id);

            if (cinemaName == null)
            {
                return RedirectToAction("Index");
            }
            return View(cinemaName);
        }
        [HttpPost]
        public IActionResult Edit(CinemaName cinemaName,IFormFile Image)
        {
            if (Image is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension (Image.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\CinemaImage", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    Image.CopyTo(stream);
                }
                cinemaName.Img = fileName;
            }

            _context.CinemaNames.Update(cinemaName);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var cinemaName = _context.CinemaNames.Find(id);

            if (cinemaName is null)
                return RedirectToAction("Index");

            _context.CinemaNames.Remove(cinemaName);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

    }
}
