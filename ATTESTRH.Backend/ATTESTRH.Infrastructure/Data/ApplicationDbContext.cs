using ATTESTRH.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ATTESTRH.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<AttestationTemplate> AttestationTemplates { get; set; }
    public DbSet<AttestationHistory> AttestationHistories { get; set; }
    public DbSet<ContractHistory> ContractHistories { get; set; }
    public DbSet<Formation> Formations { get; set; }
    public DbSet<AccessLog> AccessLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Matricule).IsUnique();
            entity.Property(e => e.Matricule).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Nom).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Prenom).IsRequired().HasMaxLength(100);
        });

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.EDS).HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
            );
        });

        // UserRole configuration (Many-to-Many)
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(ur => new { ur.UserId, ur.RoleId });

            entity.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // AttestationTemplate configuration
        modelBuilder.Entity<AttestationTemplate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Nom).IsRequired().HasMaxLength(200);
        });

        // AttestationHistory configuration
        modelBuilder.Entity<AttestationHistory>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                .WithMany(u => u.AttestationHistories)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AttestationTemplate)
                .WithMany(at => at.AttestationHistories)
                .HasForeignKey(e => e.AttestationTemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.GeneratedByUser)
                .WithMany()
                .HasForeignKey(e => e.GeneratedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ContractHistory configuration
        modelBuilder.Entity<ContractHistory>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                .WithMany(u => u.ContractHistories)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Formation configuration
        modelBuilder.Entity<Formation>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                .WithMany(u => u.Formations)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // AccessLog configuration
        modelBuilder.Entity<AccessLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.AccessDate);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 1,
                Name = "Collaborateur",
                Description = "Collaborateur standard",
                EDS = new List<string>(),
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = 2,
                Name = "Administrateur",
                Description = "Gestionnaire RH",
                EDS = new List<string> { "3270", "3252", "2250", "2254", "3259" },
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed AttestationTemplates
        modelBuilder.Entity<AttestationTemplate>().HasData(
            new AttestationTemplate
            {
                Id = 1,
                Code = "EMPLOYEUR",
                Nom = "Attestation Employeur",
                Description = "Attestation d'emploi",
                TemplatePath = "/templates/attestation_employeur.html",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AttestationTemplate
            {
                Id = 2,
                Code = "LIEU_TRAVAIL",
                Nom = "Attestation Lieu de Travail",
                Description = "Attestation de lieu de travail",
                TemplatePath = "/templates/attestation_lieu_travail.html",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AttestationTemplate
            {
                Id = 3,
                Code = "MUTUELLE",
                Nom = "Attestation Mutuelle",
                Description = "Attestation d'affiliation mutuelle",
                TemplatePath = "/templates/attestation_mutuelle.html",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AttestationTemplate
            {
                Id = 4,
                Code = "ORIAS",
                Nom = "Attestation ORIAS",
                Description = "Attestation ORIAS (types 80-86 regroupés)",
                TemplatePath = "/templates/attestation_orias.html",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
