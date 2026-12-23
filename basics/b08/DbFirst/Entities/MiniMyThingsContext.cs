using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DbFirst.Entities;

public partial class MiniMyThingsContext : DbContext
{
    public MiniMyThingsContext(DbContextOptions<MiniMyThingsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<CartLine> CartLines { get; set; }

    public virtual DbSet<CartLineOption> CartLineOptions { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerAddress> CustomerAddresses { get; set; }

    public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<OptionGroup> OptionGroups { get; set; }

    public virtual DbSet<OptionItem> OptionItems { get; set; }

    public virtual DbSet<OrderLine> OrderLines { get; set; }

    public virtual DbSet<OrderLineOption> OrderLineOptions { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductOptionGroup> ProductOptionGroups { get; set; }

    public virtual DbSet<Store> Stores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cart__3214EC07B5AAEF2C");

            entity.ToTable("Cart");

            entity.HasIndex(e => e.CustomerId, "UQ_Cart_Customer").IsUnique();

            entity.HasOne(d => d.Customer).WithOne(p => p.Cart)
                .HasForeignKey<Cart>(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cart_Customer");

            entity.HasOne(d => d.Store).WithMany(p => p.Carts)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK_Cart_Store");
        });

        modelBuilder.Entity<CartLine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CartLine__3214EC07697FD298");

            entity.ToTable("CartLine");

            entity.Property(e => e.Note).HasMaxLength(200);

            entity.HasOne(d => d.Cart).WithMany(p => p.CartLines)
                .HasForeignKey(d => d.CartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartLine_Cart");

            entity.HasOne(d => d.Product).WithMany(p => p.CartLines)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartLine_Product");
        });

        modelBuilder.Entity<CartLineOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CartLine__3214EC072F3DD949");

            entity.ToTable("CartLineOption");

            entity.HasIndex(e => new { e.CartLineId, e.OptionItemId }, "UQ_CartLineOption_CartLine_OptionItem").IsUnique();

            entity.HasOne(d => d.CartLine).WithMany(p => p.CartLineOptions)
                .HasForeignKey(d => d.CartLineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartLineOption_CartLine");

            entity.HasOne(d => d.OptionItem).WithMany(p => p.CartLineOptions)
                .HasForeignKey(d => d.OptionItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartLineOption_OptionItem");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC074F04EFBE");

            entity.ToTable("Customer");

            entity.HasIndex(e => e.Phone, "UQ_Customer_Phone").IsUnique();

            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CustomerAddress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC073C9E177B");

            entity.ToTable("CustomerAddress");

            entity.Property(e => e.Area).HasMaxLength(50);
            entity.Property(e => e.BuildingNo).HasMaxLength(10);
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.DriverNote).HasMaxLength(200);
            entity.Property(e => e.FloorNo).HasMaxLength(10);
            entity.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Street).HasMaxLength(100);

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerAddresses)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerAddress_Customer");
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC075B7141CD");

            entity.ToTable("CustomerOrder");

            entity.Property(e => e.AcceptedAtUtc).HasPrecision(0);
            entity.Property(e => e.CloseReason).HasMaxLength(200);
            entity.Property(e => e.ClosedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeliveredAtUtc).HasPrecision(0);
            entity.Property(e => e.DeliveryFee).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.OrderNote).HasMaxLength(200);
            entity.Property(e => e.PickedUpAtUtc).HasPrecision(0);
            entity.Property(e => e.PlacedAtUtc).HasPrecision(0);

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerOrder_Customer");

            entity.HasOne(d => d.DeliveryAddress).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.DeliveryAddressId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerOrder_CustomerAddress");

            entity.HasOne(d => d.Driver).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.DriverId)
                .HasConstraintName("FK_CustomerOrder_Driver");

            entity.HasOne(d => d.Store).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerOrder_Store");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Driver__3214EC07C1CFCE04");

            entity.ToTable("Driver");

            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OptionGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OptionGr__3214EC074D06403A");

            entity.ToTable("OptionGroup");

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.Store).WithMany(p => p.OptionGroups)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OptionGroup_Store");
        });

        modelBuilder.Entity<OptionItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OptionIt__3214EC07BD94B154");

            entity.ToTable("OptionItem");

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PriceDelta).HasColumnType("decimal(18, 3)");

            entity.HasOne(d => d.OptionGroup).WithMany(p => p.OptionItems)
                .HasForeignKey(d => d.OptionGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OptionItem_OptionGroup");
        });

        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderLin__3214EC07FCEAB6C5");

            entity.ToTable("OrderLine");

            entity.Property(e => e.Note).HasMaxLength(200);
            entity.Property(e => e.ProductName).HasMaxLength(100);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 3)");

            entity.HasOne(d => d.CustomerOrder).WithMany(p => p.OrderLines)
                .HasForeignKey(d => d.CustomerOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderLine_CustomerOrder");
        });

        modelBuilder.Entity<OrderLineOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderLin__3214EC0719AED55E");

            entity.ToTable("OrderLineOption");

            entity.Property(e => e.OptionName).HasMaxLength(50);
            entity.Property(e => e.PriceDelta).HasColumnType("decimal(18, 3)");

            entity.HasOne(d => d.OrderLine).WithMany(p => p.OrderLineOptions)
                .HasForeignKey(d => d.OrderLineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderLineOption_OrderLine");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Product__3214EC07C8D8F01B");

            entity.ToTable("Product");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SectionName).HasMaxLength(50);

            entity.HasOne(d => d.Store).WithMany(p => p.Products)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Store");
        });

        modelBuilder.Entity<ProductOptionGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductO__3214EC07FDF5418D");

            entity.ToTable("ProductOptionGroup");

            entity.HasIndex(e => new { e.ProductId, e.OptionGroupId }, "UQ_ProductOptionGroup_Product_OptionGroup").IsUnique();

            entity.HasOne(d => d.OptionGroup).WithMany(p => p.ProductOptionGroups)
                .HasForeignKey(d => d.OptionGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductOptionGroup_OptionGroup");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductOptionGroups)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductOptionGroup_Product");
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Store__3214EC07A915ABEB");

            entity.ToTable("Store");

            entity.Property(e => e.ClosesAt).HasPrecision(0);
            entity.Property(e => e.DeliveryFee).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.OpensAt).HasPrecision(0);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
