using System.ComponentModel.DataAnnotations;

namespace ExamDemoMVC.Models;

public class SinhVienInputViewModel
{
    [Required]
    [Display(Name = "Mã sinh viên")]
    public string MaSinhVien { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = string.Empty;
}
