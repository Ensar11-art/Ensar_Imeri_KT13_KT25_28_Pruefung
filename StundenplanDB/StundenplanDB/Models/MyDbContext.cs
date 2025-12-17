using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StundenplanDB.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Klasse> Klasses { get; set; }

    public virtual DbSet<Lehrer> Lehrers { get; set; }

    public virtual DbSet<Schulzimmer> Schulzimmers { get; set; }

    public virtual DbSet<Stundenplaneintrag> Stundenplaneintrags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=StundenplanDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klasse>(entity =>
        {
            entity.HasKey(e => e.KlasseId).HasName("PK__Klasse__A8588F78F17B2EC4");

            entity.ToTable("Klasse");

            entity.HasIndex(e => e.KlassenName, "UQ__Klasse__ED1F5039C1D01001").IsUnique();

            entity.Property(e => e.KlassenName).HasMaxLength(50);
        });

        modelBuilder.Entity<Lehrer>(entity =>
        {
            entity.HasKey(e => e.LehrerId).HasName("PK__Lehrer__08F2AB7025118345");

            entity.ToTable("Lehrer");

            entity.Property(e => e.LehrerName).HasMaxLength(100);
        });

        modelBuilder.Entity<Schulzimmer>(entity =>
        {
            entity.HasKey(e => e.SchulzimmerId).HasName("PK__Schulzim__291EE31F1D8251DF");

            entity.ToTable("Schulzimmer");

            entity.Property(e => e.ZimmerBezeichnung).HasMaxLength(50);
        });

        modelBuilder.Entity<Stundenplaneintrag>(entity =>
        {
            entity.HasKey(e => e.StundenplanId).HasName("PK__Stundenp__1216735CEBBEDA2C");

            entity.ToTable("Stundenplaneintrag");

            entity.HasOne(d => d.Klasse).WithMany(p => p.Stundenplaneintrags)
                .HasForeignKey(d => d.KlasseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Stundenpl__Klass__5165187F");

            entity.HasOne(d => d.Lehrer).WithMany(p => p.Stundenplaneintrags)
                .HasForeignKey(d => d.LehrerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Stundenpl__Lehre__52593CB8");

            entity.HasOne(d => d.Schulzimmer).WithMany(p => p.Stundenplaneintrags)
                .HasForeignKey(d => d.SchulzimmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Stundenpl__Schul__534D60F1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
