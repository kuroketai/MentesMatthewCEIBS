using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;

namespace InventoryMvcApp.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BorrowRecordsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var records = await _context.BorrowRecords
                .Include(r => r.Borrower)
                .Include(r => r.Equipment)
                .ToListAsync();
            return View(records);
        }

        public IActionResult Create()
        {
            ViewBag.BorrowerId = new SelectList(_context.Borrowers, "Id", "FullName");
            ViewBag.EquipmentId = new SelectList(_context.Equipments, "Id", "ItemName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowRecord record)
        {
            var equipment = await _context.Equipments.FindAsync(record.EquipmentId);

            if (equipment == null)
            {
                ModelState.AddModelError("EquipmentId", "Selected equipment does not exist.");
            }
            else if (!equipment.IsOperational)
            {
                ModelState.AddModelError(string.Empty,
                    $"Borrowing blocked: '{equipment.ItemName}' is currently Under Repair (not operational).");
            }
            else if (equipment.AvailableStock < record.Quantity)
            {
                ModelState.AddModelError("Quantity",
                    $"Insufficient stock: Only {equipment.AvailableStock} unit(s) of '{equipment.ItemName}' available.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.BorrowerId = new SelectList(_context.Borrowers, "Id", "FullName", record.BorrowerId);
                ViewBag.EquipmentId = new SelectList(_context.Equipments, "Id", "ItemName", record.EquipmentId);
                return View(record);
            }

            // Deduct stock upon borrow creation
            equipment!.AvailableStock -= record.Quantity;
            record.IsReturned = false;

            _context.BorrowRecords.Add(record);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(r => r.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (record == null) return NotFound();

            if (!record.IsReturned && record.Equipment != null)
            {
                record.IsReturned = true;
                record.Equipment.AvailableStock += record.Quantity;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var record = await _context.BorrowRecords
                .Include(r => r.Borrower)
                .Include(r => r.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);
            return record == null ? NotFound() : View(record);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var record = await _context.BorrowRecords
                .Include(r => r.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (record != null)
            {
                if (!record.IsReturned && record.Equipment != null)
                {
                    record.Equipment.AvailableStock += record.Quantity;
                }
                _context.BorrowRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}