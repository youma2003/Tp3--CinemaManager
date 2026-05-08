using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using maryemasma.Models.Cinema;

namespace maryemasma.Controllers
{
    public class TablesController : Controller
    {
        private readonly CinemaDbContext _context;

        public TablesController(CinemaDbContext context)
        {
            _context = context;
        }

        // GET: Tables
        public async Task<IActionResult> Index()
        {
            var cinemaDbContext = _context.Tables.Include(t => t.Producer);
            return View(await cinemaDbContext.ToListAsync());
        }

        // GET: Tables/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table = await _context.Tables
                .Include(t => t.Producer)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (table == null)
            {
                return NotFound();
            }

            return View(table);
        }

        // GET: Tables/Create
        public IActionResult Create()
        {
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id");
            return View();
        }

        // POST: Tables/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Genre,ProducerId")] Table table)
        {
            if (ModelState.IsValid)
            {
                _context.Add(table);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id", table.ProducerId);
            return View(table);
        }

        // GET: Tables/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table = await _context.Tables.FindAsync(id);
            if (table == null)
            {
                return NotFound();
            }
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id", table.ProducerId);
            return View(table);
        }

        // POST: Tables/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,ProducerId")] Table table)
        {
            if (id != table.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(table);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TableExists(table.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id", table.ProducerId);
            return View(table);
        }

        // GET: Tables/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table = await _context.Tables
                .Include(t => t.Producer)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (table == null)
            {
                return NotFound();
            }

            return View(table);
        }

        public async Task<IActionResult> TablesAndTheirProds()
        {
            var tables = await _context.Tables
                                       .Include(t => t.Producer)
                                       .ToListAsync();

            return View(tables);
        }

        // GET: Tables/SearchByTitle
        // Example: /Tables/SearchByTitle?critere=foo
        public async Task<IActionResult> SearchByTitle(string? critere)
        {
            var query = _context.Tables.Include(t => t.Producer).AsQueryable();

            if (!string.IsNullOrEmpty(critere))
            {
                query = query.Where(t => t.Title.Contains(critere));
            }

            var results = await query.ToListAsync();
            ViewData["SearchCriteria"] = critere;
            return View(results);
        }

        // GET: Tables/SearchByGenre
        public async Task<IActionResult> SearchByGenre(string? genre)
        {
            var query = _context.Tables.Include(t => t.Producer).AsQueryable();

            if (!string.IsNullOrEmpty(genre))
            {
                query = query.Where(t => t.Genre.Contains(genre));
            }

            ViewData["Genre"] = genre;
            return View(await query.ToListAsync());
        }

        // GET: Tables/SearchBy2  (filter by genre dropdown + title)
        public async Task<IActionResult> SearchBy2(string? genre, string? title)
        {
            // build genres list for dropdown
            var genres = await _context.Tables.Select(t => t.Genre).Distinct().ToListAsync();
            genres.Insert(0, "All");
            ViewData["Genres"] = new SelectList(genres);

            var query = _context.Tables.Include(t => t.Producer).AsQueryable();

            if (!string.IsNullOrEmpty(genre) && genre != "All")
            {
                query = query.Where(t => t.Genre == genre);
            }

            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(t => t.Title.Contains(title));
            }

            ViewData["SelectedGenre"] = genre;
            ViewData["TitleFilter"] = title;
            return View(await query.ToListAsync());
        }

        // GET: Tables/TablesAndTheirProds_UsingModel
        public async Task<IActionResult> TablesAndTheirProds_UsingModel()
        {
            var list = from t in _context.Tables
                       join p in _context.Producers on t.ProducerId equals p.Id
                       select new maryemasma.Models.Cinema.ProdTable
                       {
                           Title = t.Title,
                           Genre = t.Genre,
                           ProducerName = p.Name,
                           ProducerNationality = p.Nationality
                       };

            var result = await list.ToListAsync();
            return View(result);
        }

        // POST: Tables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table != null)
            {
                _context.Tables.Remove(table);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TableExists(int id)
        {
            return _context.Tables.Any(e => e.Id == id);
        }
    }
}
