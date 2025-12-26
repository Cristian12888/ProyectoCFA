using Microsoft.EntityFrameworkCore;
using PruebaCFA.Models.DTOs;
using System;
using System.Collections.Generic;
using static PruebaCFA.Models.DTOs.ConsultarDatosClientes;

namespace PruebaCFA.Models;

public partial class PruebaCfaContext : DbContext
{
    public PruebaCfaContext()
    {
    }

    public PruebaCfaContext(DbContextOptions<PruebaCfaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Direccione> Direcciones { get; set; }

    public virtual DbSet<Telefono> Telefonos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.Property(e => e.Apellido1)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Apellido2)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Genero)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nombres)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Direccione>(entity =>
        {
            entity.HasKey(e => e.IdDireccion);

            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoDireccion)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.CodigoClienteNavigation).WithMany(p => p.Direcciones)
                .HasForeignKey(d => d.CodigoCliente)
                .HasConstraintName("FK_Direcciones_Clientes");
        });

        modelBuilder.Entity<Telefono>(entity =>
        {
            entity.HasKey(e => e.IdTelefono);

            entity.Property(e => e.Telefono1).HasColumnName("Telefono");
            entity.Property(e => e.TipoTelefono)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.CodigoClienteNavigation).WithMany(p => p.Telefonos)
                .HasForeignKey(d => d.CodigoCliente)
                .HasConstraintName("FK_Telefonos_Clientes");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF971618FA22");

            entity.ToTable("Usuario");

            entity.Property(e => e.Clave)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });


        modelBuilder.Entity<ConsultarDatosClientes>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
