using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WildWays.Data;
using WildWays.Models;

namespace WildWays.Controllers
{
    public class DierenController : Controller
    {
        private readonly WildWaysContext _context;

        public DierenController(WildWaysContext context)
        {
            _context = context;
        }

        // GET: Diers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Dier.ToListAsync());
        }

        // GET: Diers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dier = await _context.Dier
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dier == null)
            {
                return NotFound();
            }

            return View(dier);
        }

        // GET: Diers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Diers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Naam,Grootte,Dieet,Geslacht,GeboorteDatum,Locatie")] Dieren dier)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dier);
        }

        // GET: Diers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dier = await _context.Dier.FindAsync(id);
            if (dier == null)
            {
                return NotFound();
            }
            return View(dier);
        }

        // POST: Diers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Naam,Grootte,Dieet,Geslacht,GeboorteDatum,Locatie")] Dieren dier)
        {
            if (id != dier.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dier);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DierExists(dier.Id))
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
            return View(dier);
        }

        // GET: Diers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dier = await _context.Dier
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dier == null)
            {
                return NotFound();
            }

            return View(dier);
        }

        // POST: Diers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dier = await _context.Dier.FindAsync(id);
            if (dier != null)
            {
                _context.Dier.Remove(dier);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DierExists(int id)
        {
            return _context.Dier.Any(e => e.Id == id);
        }
    }
}
