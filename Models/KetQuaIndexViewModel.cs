namespace ExamDemoMVC.Models;

public class KetQuaIndexViewModel
{
    public string? SearchTerm { get; set; }

    public string Status { get; set; } = "all";

    public string ExamPart { get; set; } = "all";

    public int TotalCount { get; set; }

    public int PassCount { get; set; }

    public double PassRate => TotalCount == 0 ? 0 : (double)PassCount / TotalCount * 100;

    public List<KetQuaChuanDauRa> KetQuas { get; set; } = new();
}
