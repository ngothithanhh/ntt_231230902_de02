using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ntt_231230902_de02.Models;

public partial class NgoThiThanh231230902De02Context : DbContext
{
    public NgoThiThanh231230902De02Context()
    {
    }

    public NgoThiThanh231230902De02Context(DbContextOptions<NgoThiThanh231230902De02Context> options)
        : base(options)
    {
    }

    public virtual DbSet<NttCatalog> NttCatalogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-AU65PIM\\SQLEXPRESS;Database=NgoThiThanh_231230902_de02;Trusted_Connection=True;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NttCatalog>(entity =>
        {
            entity.HasKey(e => e.NttId).HasName("PK__NttCatal__B603927E267180E7");

            entity.ToTable("NttCatalog");

            entity.Property(e => e.NttId)
                .HasMaxLength(50)
                .HasColumnName("nttId");
            entity.Property(e => e.NttCateActive).HasColumnName("nttCateActive");
            entity.Property(e => e.NttCateName)
                .HasMaxLength(255)
                .HasColumnName("nttCateName");
            entity.Property(e => e.NttCatePrice).HasColumnName("nttCatePrice");
            entity.Property(e => e.NttCateQty).HasColumnName("nttCateQty");
            entity.Property(e => e.NttPicture)
                .HasColumnType("ntext")
                .HasColumnName("nttPicture");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
