using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace p2_Enshu7_1_1C36JT.Models;

public partial class Menucontext : DbContext
{
    public Menucontext()
    {
    }

    public Menucontext(DbContextOptions<Menucontext> options)
        : base(options)
    {
    }

    public virtual DbSet<Menu> Menus { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\pyae7\\source\\repos\\p2_Enshu7_1_1C36JT\\p2_Enshu7_1_1C36JT\\Menu.mdf;Integrated Security=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__Menu__C99ED230755A1ACD");

            entity.ToTable("Menu");

            entity.Property(e => e.MenuName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
