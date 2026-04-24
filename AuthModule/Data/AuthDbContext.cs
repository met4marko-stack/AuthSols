using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using AuthModule.Models;
using AuthModule.Models.Templates;
using System.Security.Claims;

namespace AuthModule.Data
{
    public class AuthDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuthDbContext(DbContextOptions<AuthDbContext> options, IHttpContextAccessor httpContextAccessor) :
            base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }
        public DbSet<EmailVerification> EmailVerifications { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<UserRol> UserRoles { get; set; }
        public DbSet<Branch> Branches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<UserRol>(entity =>
            {
                entity.HasIndex(ur => new { ur.UserId, ur.RolId, ur.BranchId }).IsUnique();
                entity.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(ur => ur.Rol).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RolId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(ur => ur.Branch).WithMany(b => b.UserRoles).HasForeignKey(ur => ur.BranchId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Status).HasConversion<string>();
            });

            modelBuilder.Entity<UserSession>(entity =>
            {
                entity.Property(us => us.Type).HasConversion<string>();
                entity.HasOne(us => us.User).WithMany(u => u.UserSessions).HasForeignKey(us => us.UserId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Rol>(entity =>
            {
                entity.HasOne(r => r.ParentRol)
                    .WithMany(r => r.ChildRoles)
                    .HasForeignKey(r => r.RolParentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EmailVerification>(entity =>
            {
                entity.HasOne(ev => ev.User).WithMany(u => u.EmailVerifications).HasForeignKey(ev => ev.UserId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private int? GetCurrentUserId()
        {
            // Buscamos el claim del ID en el token del usuario actual
            var userIdString = _httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }

            // Retorna null si no hay usuario logueado 
            // (Por ejemplo, cuando alguien apenas se está registrando)
            return null;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<Params>();
            var currentUserId = GetCurrentUserId();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.Now;
                        entry.Entity.CreatedById = currentUserId;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.Now;
                        entry.Entity.UpdatedById = currentUserId;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.DeletedAt = DateTime.Now;
                        entry.Entity.DeletedById = currentUserId;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }

}