using System.ComponentModel.DataAnnotations;

namespace ExamDemoMVC.Models;

public class SinhVien
{
    public int Id { get; set; }

    [Required]
    public string MaSinhVien { get; set; } = string.Empty;

    [Required]
    public string HoTen { get; set; } = string.Empty;
}
