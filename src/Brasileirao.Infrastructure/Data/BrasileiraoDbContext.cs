using System;
using System.Collections.Generic;
using Brasileirao.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brasileirao.Infrastructure.Data;

public partial class BrasileiraoDbContext : DbContext
{
    public BrasileiraoDbContext(DbContextOptions<BrasileiraoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Team> Teams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_teams");

            entity.ToTable("teams");

            entity.HasIndex(e => e.Name, "ux_teams_name").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Draws).HasColumnName("draws");
            entity.Property(e => e.GoalsAgainst).HasColumnName("goals_against");
            entity.Property(e => e.GoalsFor).HasColumnName("goals_for");
            entity.Property(e => e.Losses).HasColumnName("losses");
            entity.Property(e => e.Name)
                .HasMaxLength(120)
                .HasColumnName("name");
            entity.Property(e => e.Played).HasColumnName("played");
            entity.Property(e => e.Points).HasColumnName("points");
            entity.Property(e => e.Wins).HasColumnName("wins");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
