using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _1C36JT_FURAN.Models;

public partial class LISTFIRBANK : DbContext
{
    public LISTFIRBANK()
    {
    }

    public LISTFIRBANK(DbContextOptions<LISTFIRBANK> options)
        : base(options)
    {
    }

    public virtual DbSet<List> Lists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\pyae7\\source\\repos\\1C36JT_FURAN\\1C36JT_FURAN\\BankList.mdf;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LIST__3214EC07B9C4EA05");

            entity.ToTable("LIST");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Date)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Memo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("MEMO");
            entity.Property(e => e.Time)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}