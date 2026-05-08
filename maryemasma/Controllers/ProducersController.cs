using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using maryemasma.Models.Cinema;   
using Microsoft.EntityFrameworkCore;

namespace maryemasma.Controllers
{
    public class ProducersController : Controller
    {
        CinemaDbContext _context;

        public ProducersController(CinemaDbContext context)
        {
            _context = context;
        }
        // GET: ProducersController
        public ActionResult Index()
        {
            var producers = _context.Producers.ToList();
            return View(producers);
        }


        // GET: Producers/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producer = _context.Producers.Find(id);

            if (producer == null)
            {
                return NotFound();
            }

            return View(producer);
        }


        // GET: HomeController1/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProducersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Producer producer)
        {
            try
            {
                _context.Producers.Add(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(producer);
            }
        }


        // GET: Producers/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producer = _context.Producers.Find(id);

            if (producer == null)
            {
                return NotFound();
            }

            return View(producer);
        }

        // POST: Producers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producer = _context.Producers.Find(id);

            if (producer != null)
            {
                _context.Producers.Remove(producer);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Producers/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producer = _context.Producers.Find(id);

            if (producer == null)
            {
                return NotFound();
            }

            return View(producer);
        }

        // POST: Producers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Producer producer)
        {
            if (id != producer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Producers.Update(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(producer);
        }

        public async Task<IActionResult> ProdsAndTheirTables()
        {
            var producers = await _context.Producers
                                          .Include(p => p.Tables)
                                          .ToListAsync();

            return View(producers);
        }

        // GET: Producers/ProdsAndTheirTables_UsingModel
        public async Task<IActionResult> ProdsAndTheirTables_UsingModel()
        {
            var list = from p in _context.Producers
                       join t in _context.Tables on p.Id equals t.ProducerId
                       select new ProdTable
                       {
                           Title = t.Title,
                           Genre = t.Genre,
                           ProducerName = p.Name,
                           ProducerNationality = p.Nationality
                       };

            var result = await list.ToListAsync();
            return View(result);
        }

        // GET: Producers/MyTables/5
        public async Task<IActionResult> MyTables(int? id)
        {
            if (id == null)
                return NotFound();

            var producer = await _context.Producers
                                         .Include(p => p.Tables)
                                         .FirstOrDefaultAsync(p => p.Id == id);

            if (producer == null)
                return NotFound();

            return View(producer);
        }



    }
}
