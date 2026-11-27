using Microsoft.EntityFrameworkCore;
using Nhom4_QLDeTaiNCKH.Models;

namespace Nhom4_QLDeTaiNCKH.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
        public DbSet<BoMon> BoMons { get; set; } = null!;
        public DbSet<DeTai> DeTais { get; set; } = null!;
        public DbSet<SinhVien> SinhViens { get; set; } = null!;
        public DbSet<HoSoDangKyDeTai> HoSoDangKyDeTais { get; set; } = null!;
        public DbSet<LichBaoVeDeCuong> LichBaoVeDeCuongs { get; set; } = null!;
        public DbSet<KetQuaGiaoDeTai> KetQuaGiaoDeTais { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique Constraints
            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(t => t.TenDangNhap)
                .IsUnique();

            modelBuilder.Entity<BoMon>()
                .HasIndex(b => b.TenBoMon)
                .IsUnique();

            modelBuilder.Entity<HoSoDangKyDeTai>()
                .HasIndex(h => new { h.MaSinhVien, h.MaDeTai }).IsUnique()
                .HasFilter("[TrangThai] IN (N'Chờ duyệt', N'Đạt xét duyệt', N'Chờ bảo vệ đề cương', N'Đã bảo vệ đề cương')");
            modelBuilder.Entity<LichBaoVeDeCuong>()
                .HasIndex(l => l.MaHoSo).IsUnique().HasFilter("[TrangThai] <> N'Đã hủy'");
            modelBuilder.Entity<LichBaoVeDeCuong>()
                .HasIndex(l => new { l.ThoiGianBatDau, l.ThoiGianKetThuc });

            // BoMon - DeTai (1 - N)
            modelBuilder.Entity<DeTai>()
                .HasOne(d => d.BoMon)
                .WithMany(b => b.DeTais)
                .HasForeignKey(d => d.MaBoMon)
                .OnDelete(DeleteBehavior.Restrict);

            // SinhVien - TaiKhoan (0..1 - 1)
            modelBuilder.Entity<SinhVien>()
                .HasOne(s => s.TaiKhoan)
                .WithOne(t => t.SinhVien)
                .HasForeignKey<SinhVien>(s => s.MaTaiKhoan)
                .OnDelete(DeleteBehavior.SetNull);

            // SinhVien - HoSoDangKyDeTai (1 - N)
            modelBuilder.Entity<HoSoDangKyDeTai>()
                .HasOne(h => h.SinhVien)
                .WithMany(s => s.HoSoDangKyDeTais)
                .HasForeignKey(h => h.MaSinhVien)
                .OnDelete(DeleteBehavior.Restrict);

            // DeTai - HoSoDangKyDeTai (1 - N)
            modelBuilder.Entity<HoSoDangKyDeTai>()
                .HasOne(h => h.DeTai)
                .WithMany(d => d.HoSoDangKyDeTais)
                .HasForeignKey(h => h.MaDeTai)
                .OnDelete(DeleteBehavior.Restrict);

            // HoSoDangKyDeTai - LichBaoVeDeCuong (1 - N)
            modelBuilder.Entity<LichBaoVeDeCuong>()
                .HasOne(l => l.HoSo)
                .WithMany(h => h.LichBaoVeDeCuongs)
                .HasForeignKey(l => l.MaHoSo)
                .OnDelete(DeleteBehavior.Cascade);

            // HoSoDangKyDeTai - KetQuaGiaoDeTai (1 - 0..1)
            modelBuilder.Entity<KetQuaGiaoDeTai>()
                .HasOne(k => k.HoSo)
                .WithOne(h => h.KetQuaGiaoDeTai)
                .HasForeignKey<KetQuaGiaoDeTai>(k => k.MaHoSo)
                .OnDelete(DeleteBehavior.Cascade);
        }

        private void UpdateVersions()
        {
            ChangeTracker.DetectChanges();
            foreach (var entry in ChangeTracker.Entries<SinhVien>().Where(e => e.State == EntityState.Modified))
                entry.Entity.Version = Guid.NewGuid();
            foreach (var entry in ChangeTracker.Entries<HoSoDangKyDeTai>().Where(e => e.State == EntityState.Modified))
                entry.Entity.Version = Guid.NewGuid();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            UpdateVersions();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            UpdateVersions();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
    }
}
