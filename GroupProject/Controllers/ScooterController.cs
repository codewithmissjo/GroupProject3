using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GroupProject.Models;

namespace GroupProject.Controllers
{
    public class ScooterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ScooterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Scooter
        public async Task<IActionResult> Index()
        {
            return View(await _context.Scooters.ToListAsync());
        }

        // GET: Scooter/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scooter = await _context.Scooters
                .FirstOrDefaultAsync(m => m.Id == id);
            if (scooter == null)
            {
                return NotFound();
            }

            return View(scooter);
        }

        // GET: Scooter/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Scooter/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Condition,Color,RentalStatus")] Scooter scooter)
        {
            if (ModelState.IsValid)
            {
                _context.Add(scooter);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(scooter);
        }

        // GET: Scooter/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scooter = await _context.Scooters.FindAsync(id);
            if (scooter == null)
            {
                return NotFound();
            }
            return View(scooter);
        }

        // POST: Scooter/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Condition,Color,RentalStatus")] Scooter scooter)
        {
            if (id != scooter.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(scooter);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ScooterExists(scooter.Id))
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
            return View(scooter);
        }

        // GET: Scooter/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scooter = await _context.Scooters
                .FirstOrDefaultAsync(m => m.Id == id);
            if (scooter == null)
            {
                return NotFound();
            }

            return View(scooter);
        }

        // POST: Scooter/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var scooter = await _context.Scooters.FindAsync(id);
            if (scooter != null)
            {
                _context.Scooters.Remove(scooter);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ScooterExists(int id)
        {
            return _context.Scooters.Any(e => e.Id == id);
        }
        
        public async Task<IActionResult> Rent(int? id)
        {
            var scooter = await _context.Scooters.FindAsync(id);
            if (scooter == null) return NotFound();
            return View(scooter);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int ScooterId, string StartDate, string EndDate, string? Notes)
        {
            var scooter = await _context.Scooters.FindAsync(ScooterId);
            if (scooter == null || scooter.RentalStatus != "Available")
                return NotFound();

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var rental = new Rental
            {
                ScooterId = ScooterId,
                UserId = userId,
                DateRented = StartDate,
                RentExpirationDate = EndDate,
                Notes = Notes,
                IsComplete = false,
                ScooterName = $"{scooter.Color} Scooter"
            };

            scooter.RentalStatus = "Rented";

            _context.Rentals.Add(rental);
            _context.Update(scooter);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyRentals", "Rental");
        }
    }
}
