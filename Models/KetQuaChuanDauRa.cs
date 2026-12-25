using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamDemoMVC.Models;

public class KetQuaChuanDauRa
{
    public int Id { get; set; }

    public int SinhVienId { get; set; }

    [Required]
    public string TenChuanDauRa { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0", "10", ErrorMessage = "Điểm phải nằm trong khoảng 0 đến 10.")]
    [Display(Name = "Điểm")]
    public decimal Diem { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "10", ErrorMessage = "Điểm đạt phải nằm trong khoảng 0 đến 10.")]
    [Display(Name = "Điểm đạt")]
    public decimal DiemDat { get; set; }

    [NotMapped]
    public bool Dat => Diem >= DiemDat;

    public SinhVien SinhVien { get; set; } = null!;
}
