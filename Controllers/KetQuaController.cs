using ExamDemoMVC.Data;
using ExamDemoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExamDemoMVC.Controllers;

public class KetQuaController : Controller
{
    private readonly ApplicationDbContext _context;

    public KetQuaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, string status = "all", string examPart = "all")
    {
        if (status is not ("all" or "dat" or "chuadat")
            || examPart is not ("all" or KetQuaInputViewModel.ThucHanh or KetQuaInputViewModel.TracNghiem))
        {
            return BadRequest();
        }

        var query = _context.KetQuaChuanDauRa
            .AsNoTracking()
            .Include(ketQua => ketQua.SinhVien)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();
            query = query.Where(ketQua =>
                ketQua.SinhVien.MaSinhVien.Contains(searchTerm)
                || ketQua.SinhVien.HoTen.Contains(searchTerm));
        }

        if (examPart != "all")
        {
            query = query.Where(ketQua => ketQua.TenChuanDauRa == examPart);
        }

        var totalCount = await query.CountAsync();
        var passCount = await query.CountAsync(ketQua => ketQua.Diem >= ketQua.DiemDat);

        var filteredQuery = status switch
        {
            "dat" => query.Where(ketQua => ketQua.Diem >= ketQua.DiemDat),
            "chuadat" => query.Where(ketQua => ketQua.Diem < ketQua.DiemDat),
            _ => query
        };

        var model = new KetQuaIndexViewModel
        {
            SearchTerm = searchTerm,
            Status = status,
            ExamPart = examPart,
            TotalCount = totalCount,
            PassCount = passCount,
            KetQuas = await filteredQuery
                .OrderBy(ketQua => ketQua.SinhVien.MaSinhVien)
                .ThenBy(ketQua => ketQua.TenChuanDauRa)
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new KetQuaInputViewModel();
        await PopulateSinhVienOptionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KetQuaInputViewModel model)
    {
        if (ModelState.IsValid && !await _context.SinhViens.AnyAsync(sinhVien => sinhVien.Id == model.SinhVienId))
        {
            ModelState.AddModelError(nameof(model.SinhVienId), "Sinh viên được chọn không tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateSinhVienOptionsAsync(model);
            return View(model);
        }

        var ketQua = new KetQuaChuanDauRa
        {
            SinhVienId = model.SinhVienId,
            TenChuanDauRa = model.TenChuanDauRa,
            Diem = model.Diem,
            DiemDat = model.DiemDat
        };

        _context.KetQuaChuanDauRa.Add(ketQua);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã tạo kết quả chuẩn đầu ra.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var ketQua = await _context.KetQuaChuanDauRa.FindAsync(id.Value);
        if (ketQua is null)
        {
            return NotFound();
        }

        var model = new KetQuaInputViewModel
        {
            SinhVienId = ketQua.SinhVienId,
            TenChuanDauRa = ketQua.TenChuanDauRa,
            Diem = ketQua.Diem,
            DiemDat = ketQua.DiemDat
        };

        await PopulateSinhVienOptionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KetQuaInputViewModel model)
    {
        if (ModelState.IsValid && !await _context.SinhViens.AnyAsync(sinhVien => sinhVien.Id == model.SinhVienId))
        {
            ModelState.AddModelError(nameof(model.SinhVienId), "Sinh viên được chọn không tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateSinhVienOptionsAsync(model);
            return View(model);
        }

        var ketQua = await _context.KetQuaChuanDauRa.FindAsync(id);
        if (ketQua is null)
        {
            return NotFound();
        }

        ketQua.SinhVienId = model.SinhVienId;
        ketQua.TenChuanDauRa = model.TenChuanDauRa;
        ketQua.Diem = model.Diem;
        ketQua.DiemDat = model.DiemDat;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã cập nhật kết quả chuẩn đầu ra.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var ketQua = await _context.KetQuaChuanDauRa
            .AsNoTracking()
            .Include(item => item.SinhVien)
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        return ketQua is null ? NotFound() : View(ketQua);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ketQua = await _context.KetQuaChuanDauRa.FindAsync(id);
        if (ketQua is null)
        {
            return NotFound();
        }

        _context.KetQuaChuanDauRa.Remove(ketQua);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa kết quả chuẩn đầu ra.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSinhVienOptionsAsync(KetQuaInputViewModel model)
    {
        model.SinhVienOptions = await _context.SinhViens
            .AsNoTracking()
            .OrderBy(sinhVien => sinhVien.MaSinhVien)
            .Select(sinhVien => new SelectListItem
            {
                Value = sinhVien.Id.ToString(),
                Text = sinhVien.MaSinhVien + " - " + sinhVien.HoTen
            })
            .ToListAsync();

        foreach (var option in model.SinhVienOptions)
        {
            option.Selected = option.Value == model.SinhVienId.ToString();
        }

        model.TenChuanOptions = new List<SelectListItem>
        {
            new() { Value = KetQuaInputViewModel.ThucHanh, Text = KetQuaInputViewModel.ThucHanh },
            new() { Value = KetQuaInputViewModel.TracNghiem, Text = KetQuaInputViewModel.TracNghiem }
        };

        foreach (var option in model.TenChuanOptions)
        {
            option.Selected = option.Value == model.TenChuanDauRa;
        }
    }
}
