using System.ComponentModel.DataAnnotations;

namespace ExamDemoMVC.Models;

public class KetQuaChuanDauRa
{
    public int Id { get; set; }

    public int SinhVienId { get; set; }

    [Required]
    public string TenChuanDauRa { get; set; } = string.Empty;

    [Required]
    public decimal Diem { get; set; }

    public SinhVien SinhVien { get; set; } = null!;
}
