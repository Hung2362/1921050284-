using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExamDemoMVC.Models;

public class KetQuaInputViewModel
{
    public const string ThucHanh = "Thực hành";
    public const string TracNghiem = "Trắc nghiệm";

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn sinh viên.")]
    [Display(Name = "Sinh viên")]
    public int SinhVienId { get; set; }

    [Required]
    [AllowedValues(ThucHanh, TracNghiem, ErrorMessage = "Vui lòng chọn Thực hành hoặc Trắc nghiệm.")]
    [Display(Name = "Chuẩn đầu ra")]
    public string TenChuanDauRa { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0", "10", ErrorMessage = "Điểm phải nằm trong khoảng 0 đến 10.")]
    [Display(Name = "Điểm")]
    public decimal Diem { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "10", ErrorMessage = "Điểm đạt phải nằm trong khoảng 0 đến 10.")]
    [Display(Name = "Điểm đạt")]
    public decimal DiemDat { get; set; }

    [BindNever]
    public List<SelectListItem> SinhVienOptions { get; set; } = new();

    [BindNever]
    public List<SelectListItem> TenChuanOptions { get; set; } = new();
}
