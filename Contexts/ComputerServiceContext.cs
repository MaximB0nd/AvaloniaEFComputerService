using System;
using System.Collections.Generic;
using AvaloniaDataBaseFirstComputerSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaDataBaseFirstComputerSystem;

public partial class ComputerServiceContext : DbContext
{
    public static ComputerServiceContext Shared = new ComputerServiceContext();
    private ComputerServiceContext()
    {
    }

    private  ComputerServiceContext(DbContextOptions<ComputerServiceContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FaultType> FaultTypes { get; set; }

    public virtual DbSet<RepairModel> RepairModels { get; set; }

    public virtual DbSet<SparePart> SpareParts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source=/Users/maksimbondarev/RiderProjects/AvaloniaDataBaseFirstComputerSystem/ComputerService.sqlite");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FaultType>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ModelId).HasColumnName("modelId");
            entity.Property(e => e.RepairMethods).HasColumnName("repairMethods");
            entity.Property(e => e.Symptoms).HasColumnName("symptoms");

            entity.HasOne(d => d.Model).WithMany(p => p.FaultTypes).HasForeignKey(d => d.ModelId);
        });

        modelBuilder.Entity<RepairModel>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DoDate)
                .HasColumnType("DATE")
                .HasColumnName("doDate");
            entity.Property(e => e.Features).HasColumnName("features");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Producer).HasColumnName("producer");
            entity.Property(e => e.Properties).HasColumnName("properties");
            entity.Property(e => e.Type).HasColumnName("type");
        });

        modelBuilder.Entity<SparePart>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Functions).HasColumnName("functions");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Price).HasColumnName("price");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
