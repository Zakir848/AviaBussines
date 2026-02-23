using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AviaBussines.Models;

public partial class AviaBussinesContext : DbContext
{
    public AviaBussinesContext()
    {
    }

    public AviaBussinesContext(DbContextOptions<AviaBussinesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Airplane> Airplanes { get; set; }

    public virtual DbSet<AirplaneCabineClass> AirplaneCabineClasses { get; set; }

    public virtual DbSet<CabinClass> CabinClasses { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<PilotsInfo> PilotsInfos { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }
    public virtual DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=AviaBussines;Integrated Security=True;TrustServerCertificate=True;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airplane>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC0776E09DDC");

            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.Vendor).HasMaxLength(100);

            entity.HasOne(d => d.AssistantPilot).WithMany(p => p.AirplaneAssistantPilots)
                .HasForeignKey(d => d.AssistantPilotId)
                .HasConstraintName("FK__Airplanes__Assis__6383C8BA");

            entity.HasOne(d => d.CapitanPilot).WithMany(p => p.AirplaneCapitanPilots)
                .HasForeignKey(d => d.CapitanPilotId)
                .HasConstraintName("FK__Airplanes__Capit__628FA481");
        });

        modelBuilder.Entity<AirplaneCabineClass>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC079C324EDF");

            entity.HasOne(d => d.Airplane).WithMany(p => p.AirplaneCabineClasses)
                .HasForeignKey(d => d.AirplaneId)
                .HasConstraintName("FK__AirplaneC__Airpl__74AE54BC");

            entity.HasOne(d => d.CabinClass).WithMany(p => p.AirplaneCabineClasses)
                .HasForeignKey(d => d.CabinClassId)
                .HasConstraintName("FK__AirplaneC__Cabin__75A278F5");
        });

        modelBuilder.Entity<CabinClass>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CabinCla__3214EC0749379983");

            entity.HasIndex(e => e.Name, "UQ__CabinCla__737584F678FB1EB0").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC078D5A6C1B");

            entity.HasIndex(e => e.AirportCode, "UQ__Cities__4B6773530F6CF826").IsUnique();

            entity.Property(e => e.AirportCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<PilotsInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pilots_I__3214EC07F34A7062");

            entity.ToTable("Pilots_Info");

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Salary).HasColumnType("money");
            entity.Property(e => e.Surname).HasMaxLength(100);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Schedule__3214EC076964BC8B");

            entity.Property(e => e.ArrivalTime).HasPrecision(0);
            entity.Property(e => e.CabinClassId).HasDefaultValue(1);
            entity.Property(e => e.DepartureTime).HasPrecision(0);
            entity.Property(e => e.BasePrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Airplane).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.AirplaneId)
                .HasConstraintName("FK__Schedules__Airpl__6B24EA82");

            entity.HasOne(d => d.CabinClass).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.CabinClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schedules__Cabin__05D8E0BE");

            entity.HasOne(d => d.FromCity).WithMany(p => p.ScheduleFromCities)
                .HasForeignKey(d => d.FromCityId)
                .HasConstraintName("FK__Schedules__FromC__6C190EBB");

            entity.HasOne(d => d.ToCity).WithMany(p => p.ScheduleToCities)
                .HasForeignKey(d => d.ToCityId)
                .HasConstraintName("FK__Schedules__ToCit__6D0D32F4");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tickets__3214EC07C18C37BA");

            entity.Property(e => e.PassengerName).HasMaxLength(100);
            entity.Property(e => e.SeatNumber).HasMaxLength(10);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");

            entity.HasOne(d => d.Schedule).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK__Tickets__Schedul__09A971A2");

        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
