using System;
using System.Collections.Generic;
using System.Linq;
using AvaloniaDataBaseFirstComputerSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaDataBaseFirstComputerSystem;

public partial class ComputerServiceContext : DbContext
{
    public ComputerServiceContext()
    {
    }

    public ComputerServiceContext(DbContextOptions<ComputerServiceContext> options)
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
            entity.HasKey(e => new { e.Id, e.ModelId });

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ModelId).HasColumnName("modelId");
            entity.Property(e => e.Description).HasColumnName("description");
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

    List<RepairModel> GetDisplayRepairModels()
    {
        return RepairModels
            .Where(model => model.Name.Contains("Display"))
            .ToList();
    }

    List<RepairModel> GetRepairModelsBetweenDates(DateTime startDate, DateTime endDate)
    {
        return RepairModels
            .Where(model => model.DoDate >= startDate && model.DoDate <= endDate)
            .ToList();
    }

    List<RepairModel> GetRepairModelsWithFaultTypes()
    {
        return RepairModels
            .GroupJoin(FaultTypes, 
                model => model.Id, 
                type => type.ModelId,
                (model, type) =>
                    new RepairModel
                    {
                        Id = model.Id,
                        Name = model.Name,
                        Type = model.Type,
                        Producer = model.Producer,
                        Properties = model.Properties,
                        Features = model.Features,
                        DoDate = model.DoDate,
                        FaultTypes = type.ToList()
                    }
                )
            .ToList();
    }

    int GetCountOfRepairModels()
    {
        return RepairModels.Count();
    }
}
