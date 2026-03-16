using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Task_Manger.Models;

public partial class QlCongViecContext : DbContext
{
    public QlCongViecContext()
    {
    }

    public QlCongViecContext(DbContextOptions<QlCongViecContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CongViec> CongViecs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CongViec>(entity =>
        {
            entity.HasKey(e => e.MaCongViec).HasName("PK___CongVie__CDBE9810674A89F4");

            entity.ToTable("_CongViec");

            entity.Property(e => e.MaCongViec).HasColumnName("maCongViec");
            entity.Property(e => e.NgayThucHien)
                .HasMaxLength(50)
                .HasColumnName("ngayThucHien");
            entity.Property(e => e.NoiDung)
                .HasMaxLength(50)
                .HasColumnName("noiDung");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tenDangNhap");

            entity.HasOne(d => d.TenDangNhapNavigation).WithMany(p => p.CongViecs)
                .HasForeignKey(d => d.TenDangNhap)
                .HasConstraintName("FK___CongViec__tenDa__398D8EEE");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.TenDangNhap).HasName("PK___User__59267D4B6F975EE7");

            entity.ToTable("_User");

            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tenDangNhap");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("matKhau");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
