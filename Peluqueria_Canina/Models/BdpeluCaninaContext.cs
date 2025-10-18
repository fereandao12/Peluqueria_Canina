using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Peluqueria_Canina.Models;

public partial class BdpeluCaninaContext : DbContext
{
    public BdpeluCaninaContext()
    {
    }

    public BdpeluCaninaContext(DbContextOptions<BdpeluCaninaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Dueño> Dueños { get; set; }

    public virtual DbSet<Mascota> Mascotas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    
        

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dueño>(entity =>
        {
            entity.HasKey(e => e.IdDuenio).HasName("PK__Dueño__6FE57402F2BC70AB");

            entity.ToTable("Dueño");

            entity.HasIndex(e => e.Dni, "UQ__Dueño__D87608A70D0D36E9").IsUnique();

            entity.Property(e => e.IdDuenio).HasColumnName("idDuenio");
            entity.Property(e => e.Celular)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("celular");
            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("dni");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.HasKey(e => e.IdMascota).HasName("PK__Mascotas__8E068112D8228E2B");

            entity.Property(e => e.IdMascota).HasColumnName("idMascota");
            entity.Property(e => e.Alergico)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("alergico");
            entity.Property(e => e.AtencionEspecial)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("atencion_especial");
            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.IdDuenio).HasColumnName("idDuenio");
            entity.Property(e => e.Imagen)
                .IsUnicode(false)
                .HasColumnName("imagen");
            entity.Property(e => e.NombreMascota)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre_mascota");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");
            entity.Property(e => e.Raza)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("raza");

            entity.HasOne(d => d.oDuenio).WithMany(p => p.Mascota)
                .HasForeignKey(d => d.IdDuenio)
                .HasConstraintName("FK_Mascota_Dueño");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
