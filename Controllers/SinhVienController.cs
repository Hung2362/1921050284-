using ExamDemoMVC.Data;
using ExamDemoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamDemoMVC.Controllers;

public class SinhVienController : Controller
{
    private readonly ApplicationDbContext _context;

    public SinhVienController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm)
    {
        var query = _context.SinhViens.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();
            query = query.Where(sinhVien =>
                sinhVien.MaSinhVien.Contains(searchTerm)
                || sinhVien.HoTen.Contains(searchTerm));
        }

        var model = new SinhVienIndexViewModel
        {
            SearchTerm = searchTerm,
            SinhViens = await query.OrderBy(sinhVien => sinhVien.MaSinhVien).ToListAsync()
        };

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new SinhVienInputViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SinhVienInputViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.SinhViens.Add(new SinhVien
        {
            MaSinhVien = model.MaSinhVien.Trim(),
            HoTen = model.HoTen.Trim()
        });
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã thêm sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var sinhVien = await _context.SinhViens.FindAsync(id.Value);
        if (sinhVien is null)
        {
            return NotFound();
        }

        return View(new SinhVienInputViewModel
        {
            MaSinhVien = sinhVien.MaSinhVien,
            HoTen = sinhVien.HoTen
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SinhVienInputViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sinhVien = await _context.SinhViens.FindAsync(id);
        if (sinhVien is null)
        {
            return NotFound();
        }

        sinhVien.MaSinhVien = model.MaSinhVien.Trim();
        sinhVien.HoTen = model.HoTen.Trim();
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã cập nhật sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var sinhVien = await _context.SinhViens
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        if (sinhVien is null)
        {
            return NotFound();
        }

        ViewData["KetQuaCount"] = await _context.KetQuaChuanDauRa
            .CountAsync(item => item.SinhVienId == id.Value);

        return View(sinhVien);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sinhVien = await _context.SinhViens.FindAsync(id);
        if (sinhVien is null)
        {
            return NotFound();
        }

        _context.SinhViens.Remove(sinhVien);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa sinh viên và các kết quả liên quan.";
        return RedirectToAction(nameof(Index));
    }
}
