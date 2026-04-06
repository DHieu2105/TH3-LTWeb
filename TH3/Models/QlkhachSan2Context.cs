using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TH3.Models;

public partial class QlkhachSan2Context : DbContext
{
    public QlkhachSan2Context()
    {
    }

    public QlkhachSan2Context(DbContextOptions<QlkhachSan2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Anhchitietloaiphong> Anhchitietloaiphongs { get; set; }

    public virtual DbSet<Chitietphongdat> Chitietphongdats { get; set; }

    public virtual DbSet<Hoadontt> Hoadontts { get; set; }

    public virtual DbSet<Khachhang> Khachhangs { get; set; }

    public virtual DbSet<Loaiphong> Loaiphongs { get; set; }

    public virtual DbSet<Nhanvien> Nhanviens { get; set; }

    public virtual DbSet<Phieudat> Phieudats { get; set; }

    public virtual DbSet<Phieuthue> Phieuthues { get; set; }

    public virtual DbSet<Phong> Phongs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-9CKDHNV;Initial Catalog=QLKhachSan2;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Anhchitietloaiphong>(entity =>
        {
            entity.HasKey(e => new { e.MaLp, e.MaAnh }).HasName("pk_ANHCHITIETLOAIPHONG");

            entity.ToTable("ANHCHITIETLOAIPHONG");

            entity.Property(e => e.MaLp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaLP");
            entity.Property(e => e.MaAnh)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhChiTiet)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.MaLpNavigation).WithMany(p => p.Anhchitietloaiphongs)
                .HasForeignKey(d => d.MaLp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ANHCHITIETLOAIPHONG_PHONG");
        });

        modelBuilder.Entity<Chitietphongdat>(entity =>
        {
            entity.HasKey(e => new { e.MaBooking, e.MaLp }).HasName("PK__CHITIETP__162F4B223684A6B7");

            entity.ToTable("CHITIETPHONGDAT");

            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaLp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaLP");
            entity.Property(e => e.Slphong).HasColumnName("SLPhong");

            entity.HasOne(d => d.MaBookingNavigation).WithMany(p => p.Chitietphongdats)
                .HasForeignKey(d => d.MaBooking)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CHITIETPHONGDAT_PHIEUDAT");

            entity.HasOne(d => d.MaLpNavigation).WithMany(p => p.Chitietphongdats)
                .HasForeignKey(d => d.MaLp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CHITIETPHONGDAT_LOAIPHONG");
        });

        modelBuilder.Entity<Hoadontt>(entity =>
        {
            entity.HasKey(e => e.MaHdtt).HasName("PK__HOADONTT__141754EBA37F471E");

            entity.ToTable("HOADONTT");

            entity.Property(e => e.MaHdtt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaHDTT");
            entity.Property(e => e.Ghichu).HasMaxLength(100);
            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaNv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaNV");
            entity.Property(e => e.NgayLapHd)
                .HasColumnType("datetime")
                .HasColumnName("NgayLapHD");
            entity.Property(e => e.NgayTt)
                .HasColumnType("datetime")
                .HasColumnName("NgayTT");
            entity.Property(e => e.PhuongthucTt)
                .HasMaxLength(50)
                .HasColumnName("PhuongthucTT");

            entity.HasOne(d => d.MaBookingNavigation).WithMany(p => p.Hoadontts)
                .HasForeignKey(d => d.MaBooking)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HOADONTT_PHIEUDAT");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.Hoadontts)
                .HasForeignKey(d => d.MaNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HOADONTT_NHANVIEN");
        });

        modelBuilder.Entity<Khachhang>(entity =>
        {
            entity.HasKey(e => e.MaKh).HasName("PK__KHACHHAN__2725CF1E2C080BA9");

            entity.ToTable("KHACHHANG");

            entity.Property(e => e.MaKh)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaKH");
            entity.Property(e => e.Cccd)
                .HasMaxLength(12)
                .HasColumnName("CCCD");
            entity.Property(e => e.Diachi).HasMaxLength(50);
            entity.Property(e => e.Dienthoai)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenKh)
                .HasMaxLength(50)
                .HasColumnName("TenKH");
        });

        modelBuilder.Entity<Loaiphong>(entity =>
        {
            entity.HasKey(e => e.MaLp).HasName("PK__LOAIPHON__2725C777DA9C3194");

            entity.ToTable("LOAIPHONG");

            entity.Property(e => e.MaLp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaLP");
            entity.Property(e => e.AnhLoaiPhong)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Dongiaphong).HasColumnType("money");
            entity.Property(e => e.Kieuphong).HasMaxLength(50);
        });

        modelBuilder.Entity<Nhanvien>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK__NHANVIEN__2725D70A869BBF18");

            entity.ToTable("NHANVIEN");

            entity.Property(e => e.MaNv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaNV");
            entity.Property(e => e.AnhChanDung)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ChucVu).HasMaxLength(50);
            entity.Property(e => e.Sdt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.SoCccd)
                .HasMaxLength(12)
                .HasColumnName("SoCCCD");
            entity.Property(e => e.TenNv)
                .HasMaxLength(50)
                .HasColumnName("TenNV");
        });

        modelBuilder.Entity<Phieudat>(entity =>
        {
            entity.HasKey(e => e.MaBooking).HasName("PK__PHIEUDAT__745D175504687CB8");

            entity.ToTable("PHIEUDAT");

            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaKh)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaKH");
            entity.Property(e => e.Phuongthucdatcoc)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tiendatcoc).HasColumnType("money");

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.Phieudats)
                .HasForeignKey(d => d.MaKh)
                .HasConstraintName("FK_PHIEUDAT_KHACHHANG");
        });

        modelBuilder.Entity<Phieuthue>(entity =>
        {
            entity.HasKey(e => e.MaPt).HasName("PK__PHIEUTHU__2725E7F69E5A7287");

            entity.ToTable("PHIEUTHUE");

            entity.Property(e => e.MaPt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaPT");
            entity.Property(e => e.AnhCccdkhach1)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("AnhCCCDKhach1");
            entity.Property(e => e.AnhCccdkhach2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("AnhCCCDKhach2");
            entity.Property(e => e.AnhCccdkhach3)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("AnhCCCDKhach3");
            entity.Property(e => e.AnhCccdkhach4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("AnhCCCDKhach4");
            entity.Property(e => e.Kmphong).HasColumnName("KMPhong");
            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Maphong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Thoigiancheckin).HasColumnType("datetime");
            entity.Property(e => e.Thoigiancheckout).HasColumnType("datetime");
            entity.Property(e => e.ThoigianlapPt)
                .HasColumnType("datetime")
                .HasColumnName("ThoigianlapPT");

            entity.HasOne(d => d.MaBookingNavigation).WithMany(p => p.Phieuthues)
                .HasForeignKey(d => d.MaBooking)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PHIEUTHUE_PHIEUDAT");

            entity.HasOne(d => d.MaphongNavigation).WithMany(p => p.Phieuthues)
                .HasForeignKey(d => d.Maphong)
                .HasConstraintName("FK_PHIEUTHUE_PHONG");
        });

        modelBuilder.Entity<Phong>(entity =>
        {
            entity.HasKey(e => e.Maphong).HasName("PK__PHONG__2C165BDC70EB156C");

            entity.ToTable("PHONG");

            entity.Property(e => e.Maphong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhDaiDien)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.MaLp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaLP");
            entity.Property(e => e.TinhTrang).HasMaxLength(50);

            entity.HasOne(d => d.MaLpNavigation).WithMany(p => p.Phongs)
                .HasForeignKey(d => d.MaLp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PHONG_LOAIPHONG");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
