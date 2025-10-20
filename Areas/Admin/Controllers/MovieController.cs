using Cinema.DataAccess;
using Cinema.Models;
using Cinema.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MovieController : Controller
    {
        ApplicationDbContext _context = new();
        public IActionResult Index()
        {
            var movie = _context.Movies.AsNoTracking().AsQueryable();
            return View(movie.Select(e => new
            {
                e.Id,
                e.Title,
                e.Description,
                e.Status,
                e.Price,
                e.ShowTime,
                e.MainImg,
                cinemaName = e.Cinema.Name,
                categoryName = e.Category.Name,
            }).AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            var viewModel = new MovieVM
            {
                CinemaNames = _context.CinemaNames.ToList(),
                Categories = _context.Categories.ToList(),
                Movie = new Movie()
            };
            return View(viewModel);
        }


        [HttpPost]
        public IActionResult Create(Movie movie, IFormFile MainImg,List<IFormFile> SubImg, int id)
        {
            
            #region CreateMainImg
            if(MainImg is not null && MainImg.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(MainImg.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages", fileName);

                using(var stream = System.IO.File.Create(filePath))
                {
                    MainImg.CopyTo(stream);
                }
                movie.MainImg = fileName;
                
            }
            #endregion

            var movieCreated = _context.Movies.Add(movie);
            _context.SaveChanges();

            #region CreateSubImage
            if(SubImg is not null && SubImg.Count > 0)
            {
                foreach (var item in SubImg)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(item.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        item.CopyTo(stream);
                    }
                    _context.MovieSubImageas.Add(new()
                    {
                        Img = fileName,
                        Id = movieCreated.Entity.Id
                    });
                }
                _context.SaveChanges();
            }
            #endregion
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Include(e => e.MovieSubImgs).FirstOrDefault(e => e.Id == id);

            if (movie is null)

                return RedirectToAction("NotFoundPage", "Home");

            return View(new MovieVM
            {
                Movie = movie,
                CinemaNames = _context.CinemaNames.ToList(),
                Categories = _context.Categories.ToList(),
                MovieSubImage = _context.MovieSubImageas.AsNoTracking().AsEnumerable().Where(e => e.MovieId == id).ToList(),
            });

        }

        [HttpPost]
        public IActionResult Edit(Movie movie, IFormFile? MainImg, List<IFormFile>? SubImgs)
        {
            var movieInDb = _context.Movies.AsNoTracking().FirstOrDefault(e=>e.Id == movie.Id);
            if(movie is null)
            {
                return RedirectToAction("index");
            }

            #region MainImg
            if(MainImg is not null && MainImg.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(MainImg.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    MainImg.CopyTo(stream);
                }
                movie.MainImg = movieInDb.MainImg;
            }
            #endregion

            #region SubImg
            if(SubImgs is not null && SubImgs.Count > 0)
            {
                var oldSubImages = _context.MovieSubImageas.AsEnumerable().Where(e => e.MovieId == movie.Id);
                foreach (var item in oldSubImages)
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages\\SubImages", item.Img);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
                _context.RemoveRange(oldSubImages);
                foreach (var item in SubImgs)
                {
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages\\SubImages", fileName);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            item.CopyTo(stream);
                        }

                        _context.MovieSubImageas.Add(new()
                        {
                            Img = fileName,
                            MovieId = movie.Id,
                        });
                    }
                }
                _context.SaveChanges();
            }
            _context.Movies.Update(movie);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
            #endregion
        }

        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie is null)
                return RedirectToAction("Index");

            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
