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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<KetQuaChuanDauRa>()
            .Property(ketQua => ketQua.Diem)
            .HasPrecision(5, 2);

        modelBuilder.Entity<KetQuaChuanDauRa>()
            .Property(ketQua => ketQua.DiemDat)
            .HasPrecision(5, 2);
    }
}
