using Microsoft.EntityFrameworkCore;
using Thuexemay.Models;

namespace Thuexemay.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<XeMay> XeMays { get; set; } = null!;
        public DbSet<DanhMucXe> DanhMucXes { get; set; } = null!;
        public DbSet<DonDatXe> DonDatXes { get; set; } = null!;
        public DbSet<ThanhToan> ThanhToans { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== USERS ====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.SDT);

                entity.Property(e => e.Ten).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
                entity.Property(e => e.MatKhauHash).IsRequired();
                entity.Property(e => e.SDT).HasMaxLength(15);
                entity.Property(e => e.Avatar).HasMaxLength(500);
                entity.Property(e => e.Role).HasMaxLength(20).HasDefaultValue("User");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETUTCDATE()");
            });

            // ==================== DANH MUC XE ====================
            modelBuilder.Entity<DanhMucXe>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.TenDanhMuc);

                entity.Property(e => e.TenDanhMuc).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Icon).HasMaxLength(100);
                entity.Property(e => e.MoTa).HasMaxLength(500);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // ==================== XE MAY ====================
            modelBuilder.Entity<XeMay>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.TenXe);
                entity.HasIndex(e => e.TrangThai);
                entity.HasIndex(e => e.DanhMucXeId);

                entity.Property(e => e.TenXe).HasMaxLength(100).IsRequired();
                entity.Property(e => e.GiaTheoNgay).HasColumnType("decimal(18,0)").IsRequired();
                entity.Property(e => e.GiaTheoGio).HasColumnType("decimal(18,0)");
                entity.Property(e => e.HinhAnh).HasMaxLength(500).HasDefaultValue("/img/default-xe.jpg");
                entity.Property(e => e.BienSo).HasMaxLength(20);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETUTCDATE()");

                // Enum conversion - no default value here, use model default
                entity.Property(e => e.TrangThai)
                    .HasConversion<string>()
                    .HasMaxLength(30);

                // Relationship: XeMay -> DanhMucXe (many-to-one)
                entity.HasOne(e => e.DanhMucXe)
                    .WithMany(d => d.XeMays)
                    .HasForeignKey(e => e.DanhMucXeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== DON DAT XE ====================
            modelBuilder.Entity<DonDatXe>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.XeMayId);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.SDT);
                entity.HasIndex(e => e.TrangThai);
                entity.HasIndex(e => e.NgayDat);

                entity.Property(e => e.TenKhach).HasMaxLength(100).IsRequired();
                entity.Property(e => e.SDT).HasMaxLength(15).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(256);
                entity.Property(e => e.DiaChiNhan).HasMaxLength(500).IsRequired();
                entity.Property(e => e.DiaChiTra).HasMaxLength(500).IsRequired();
                entity.Property(e => e.TongTien).HasColumnType("decimal(18,0)");
                entity.Property(e => e.NgayDat).HasDefaultValueSql("GETUTCDATE()");

                // Enum conversion - no default value here, use model default
                entity.Property(e => e.TrangThai)
                    .HasConversion<string>()
                    .HasMaxLength(30);

                // Relationship: DonDatXe -> XeMay (many-to-one)
                entity.HasOne(e => e.XeMay)
                    .WithMany(x => x.DonDatXes)
                    .HasForeignKey(e => e.XeMayId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship: DonDatXe -> User (many-to-one, nullable)
                entity.HasOne(e => e.User)
                    .WithMany(u => u.DonDatXes)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== THANH TOAN ====================
            modelBuilder.Entity<ThanhToan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.DonDatXeId).IsUnique(); // 1-1 relationship
                entity.HasIndex(e => e.MaGiaoDich);
                entity.HasIndex(e => e.TrangThai);

                entity.Property(e => e.SoTien).HasColumnType("decimal(18,0)").IsRequired();
                entity.Property(e => e.PhuongThuc).HasMaxLength(30).IsRequired();
                entity.Property(e => e.TrangThai).HasMaxLength(20);
                entity.Property(e => e.MaGiaoDich).HasMaxLength(100);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETUTCDATE()");

                // Enum conversions
                entity.Property(e => e.PhuongThuc).HasConversion<string>();
                entity.Property(e => e.TrangThai).HasConversion<string>();

                // Relationship: ThanhToan -> DonDatXe (one-to-one)
                entity.HasOne(e => e.DonDatXe)
                    .WithOne(d => d.ThanhToan)
                    .HasForeignKey<ThanhToan>(e => e.DonDatXeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
