using System;
using System.Collections.Generic;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Models.Entities.Inventario;
using ALMACEN_V01.Models.Entities.Movimientos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Data;

public partial class AlmacenSistemaContext : DbContext
{
    public AlmacenSistemaContext()
    {
    }

    public AlmacenSistemaContext(DbContextOptions<AlmacenSistemaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }
    public virtual DbSet<Categoria> Categoria { get; set; }
    public virtual DbSet<Proveedor> Proveedor { get; set; }
    public virtual DbSet<CentroDeCosto> CentroDeCosto { get; set; }
    public virtual DbSet<Maquina> Maquina { get; set; }
    public virtual DbSet<Receptor> Receptor { get; set; }
    public virtual DbSet<Ubicacion> Ubicacion { get; set; }
    public virtual DbSet<TipoInventario> TipoInventario { get; set; }
    public virtual DbSet<Producto> Producto { get; set; }
    public virtual DbSet<Entrada> Entrada { get; set; }
    public virtual DbSet<DetalleEntrada> DetalleEntrada { get; set; }
    public virtual DbSet<Salida> Salida { get; set; }
    public virtual DbSet<DetalleSalida> DetalleSalida { get; set; }
    public virtual DbSet<InventarioStock> Inventario { get; set; }






    /*  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
          => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

      */


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Rol__3214EC0736159C27");

            entity.ToTable("Rol");

            entity.HasIndex(e => e.Nombre, "UQ__Rol__75E3EFCF7DC8CB08").IsUnique();

            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_creacion");
            entity.Property(e => e.FechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_modificacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioCreacionId).HasColumnName("Usuario_creacion_id");
            entity.Property(e => e.UsuarioModificacionId).HasColumnName("Usuario_modificacion_id");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC07F8D73A86");

            entity.ToTable("Usuario");

            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_creacion");
            entity.Property(e => e.FechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_modificacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rol_id).HasColumnName("Rol_id");
            entity.Property(e => e.UsuarioCreacionId).HasColumnName("Usuario_creacion_id");
            entity.Property(e => e.UsuarioModificacionId).HasColumnName("Usuario_modificacion_id");

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Rol_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
