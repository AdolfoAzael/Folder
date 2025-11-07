using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ApiExamen.Modelos;

public partial class BcpExamenContext : DbContext
{
    public BcpExamenContext()
    {
    }

    public BcpExamenContext(DbContextOptions<BcpExamenContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cuenta> Cuentas { get; set; }

    public virtual DbSet<Moneda> Moneda { get; set; }

    public virtual DbSet<Movimiento> Movimientos { get; set; }

    public virtual DbSet<TipoDeCambio> TipoDeCambios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cuenta>(entity =>
        {
            entity.HasKey(e => e.NroCuenta).HasName("PK__CUENTAS__6390221152D18D2E");

            entity.ToTable("CUENTAS");

            entity.Property(e => e.NroCuenta)
                .HasMaxLength(14)
                .HasColumnName("nro_cuenta");
            entity.Property(e => e.IdCuenta)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_cuenta");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("moneda");
            entity.Property(e => e.Nombre)
                .HasMaxLength(40)
                .HasColumnName("nombre");
            entity.Property(e => e.Saldo)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("saldo");
            entity.Property(e => e.Tipo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Moneda>(entity =>
        {
            entity.HasKey(e => e.IdMoneda);

            entity.ToTable("MONEDA");

            entity.Property(e => e.IdMoneda).HasColumnName("id_moneda");
            entity.Property(e => e.ConceptoMoneda)
                .HasMaxLength(1)
                .HasColumnName("concepto_moneda");
            entity.Property(e => e.Monedau)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("moneda");
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento);

            entity.ToTable("MOVIMIENTO");

            entity.Property(e => e.IdMovimiento).HasColumnName("id_movimiento");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Importe)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("importe");
            entity.Property(e => e.NroCuenta)
                .HasMaxLength(14)
                .HasColumnName("nro_cuenta");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo");

            entity.HasOne(d => d.NroCuentaNavigation).WithMany(p => p.Movimientos)
                .HasForeignKey(d => d.NroCuenta)
                .HasConstraintName("FK_cuenta_movimiento");
        });

        modelBuilder.Entity<TipoDeCambio>(entity =>
        {
            entity.HasKey(e => e.IdTipoCambio).HasName("PK__TIPO_DE___A45C504524B858AD");

            entity.ToTable("TIPO_DE_CAMBIO");

            entity.Property(e => e.IdTipoCambio).HasColumnName("id_tipo_cambio");
            entity.Property(e => e.Oficial).HasColumnName("oficial");
            entity.Property(e => e.Paralelo).HasColumnName("paralelo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
