using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using velosipediki.Models;

namespace velosipediki.Context;

public partial class VelosipedContext : DbContext
{
    public VelosipedContext()
    {
    }

    public VelosipedContext(DbContextOptions<VelosipedContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adsre> Adsres { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=velosiped;Username=postgres;Password=admin");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adsre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("adsres_pkey");

            entity.ToTable("adsres");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Pvz).HasColumnName("pvz");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.DateDelivery).HasColumnName("date_delivery");
            entity.Property(e => e.DateOrder).HasColumnName("date_order");
            entity.Property(e => e.DresId).HasColumnName("dres_id");
            entity.Property(e => e.Kolvo).HasColumnName("kolvo");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TovarId).HasColumnName("tovar_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Dres).WithMany(p => p.Orders)
                .HasForeignKey(d => d.DresId)
                .HasConstraintName("orders_dres_id_fkey");

            entity.HasOne(d => d.Tovar).WithMany(p => p.Orders)
                .HasForeignKey(d => d.TovarId)
                .HasConstraintName("orders_article_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("orders_user_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tovars_pkey");

            entity.ToTable("tovars");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Article).HasColumnName("article");
            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.Colvo).HasColumnName("colvo");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.Creator).HasColumnName("creator");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.EdIzmer).HasColumnName("ed_izmer");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Seller).HasColumnName("seller");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login).HasColumnName("login");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
