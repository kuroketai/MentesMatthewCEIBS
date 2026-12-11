using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;

namespace InventoryMvcApp.Controllers
{
    public class BorrowersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BorrowersController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Borrowers.Include(b => b.BorrowRecords).ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Borrower borrower)
        {
            if (!ModelState.IsValid) return View(borrower);
            _context.Add(borrower);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var borrower = await _context.Borrowers.FindAsync(id);
            return borrower == null ? NotFound() : View(borrower);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Borrower borrower)
        {
            if (id != borrower.Id) return NotFound();
            if (!ModelState.IsValid) return View(borrower);
            _context.Update(borrower);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var borrower = await _context.Borrowers.FirstOrDefaultAsync(b => b.Id == id);
            return borrower == null ? NotFound() : View(borrower);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var borrower = await _context.Borrowers.FindAsync(id);
            if (borrower != null)
            {
                _context.Borrowers.Remove(borrower);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}