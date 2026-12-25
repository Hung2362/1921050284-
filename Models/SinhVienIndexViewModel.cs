namespace ExamDemoMVC.Models;

public class SinhVienIndexViewModel
{
    public string? SearchTerm { get; set; }

    public List<SinhVien> SinhViens { get; set; } = new();
}
