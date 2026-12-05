using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BirilloToolApi.Models;

public partial class DevBirilloToolContext : DbContext
{
    public DevBirilloToolContext()
    {
    }

    public DevBirilloToolContext(DbContextOptions<DevBirilloToolContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alimentazione> Alimentaziones { get; set; }

    public virtual DbSet<TipoAlimentazione> TipoAlimentaziones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alimentazione>(entity =>
        {
            entity.ToTable("alimentazione");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Data).HasColumnName("data");
            entity.Property(e => e.Ora).HasColumnName("ora");
            entity.Property(e => e.Tipo).HasColumnName("tipo");

            entity.HasOne(d => d.TipoNavigation).WithMany(p => p.Alimentaziones)
                .HasForeignKey(d => d.Tipo)
                .HasConstraintName("FK_alimentazione_tipo_alimentazione");
        });

        modelBuilder.Entity<TipoAlimentazione>(entity =>
        {
            entity.ToTable("tipo_alimentazione");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("nome");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
