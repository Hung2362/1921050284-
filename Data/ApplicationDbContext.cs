using ExamDemoMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamDemoMVC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<SinhVien> SinhViens => Set<SinhVien>();

    public DbSet<KetQuaChuanDauRa> KetQuaChuanDauRa => Set<KetQuaChuanDauRa>();
}
