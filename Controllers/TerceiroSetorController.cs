using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_NDD.Data;
using MVC_NDD.Models;

namespace MVC_NDD.Controllers
{
    public class TerceiroSetorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerceiroSetorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TerceiroSetor
        [Authorize]
        public async Task<IActionResult> Index()
        {
            return View(await _context.TerceiroSetores.ToListAsync());
        }

        // GET: TerceiroSetor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }

        // GET: TerceiroSetor/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: TerceiroSetor/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,RazaoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        // GET: TerceiroSetor/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetores.FindAsync(id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }
            return View(terceiroSetor);
        }

        // POST: TerceiroSetor/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RazaoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (id != terceiroSetor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(terceiroSetor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerceiroSetorExists(terceiroSetor.Id))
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
            return View(terceiroSetor);
        }

        // GET: TerceiroSetor/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }

        // POST: TerceiroSetor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var terceiroSetor = await _context.TerceiroSetores.FindAsync(id);
            if (terceiroSetor != null)
            {
                _context.TerceiroSetores.Remove(terceiroSetor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TerceiroSetorExists(int id)
        {
            return _context.TerceiroSetores.Any(e => e.Id == id);
        }
    }
}
