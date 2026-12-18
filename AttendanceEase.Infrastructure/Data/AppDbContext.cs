using AttendanceEase.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Infrastructure.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            
        }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserDetails> UserDetails { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Role Primary Key
            modelBuilder.Entity<Role>()
                .HasKey(r => r.RoleID);

            // User Primary Key
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            // UserDetails Primary Key
            modelBuilder.Entity<UserDetails>()
                .HasKey(ud => ud.UserID);

            // Attendance Primary Key
            modelBuilder.Entity<Attendance>()
                .HasKey(a => a.AttendanceID);

            // Role - User (One to Many)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleID);

            // User - UserDetails (One to One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserDetails)
                .WithOne(ud => ud.User)
                .HasForeignKey<UserDetails>(ud => ud.UserID)
                .HasPrincipalKey<User>(u => u.Id);

            // User - Attendance (One to Many)
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.User)
                .WithMany(u => u.Attendances)
                .HasForeignKey(a => a.UserID)
                .HasPrincipalKey(u => u.Id);
        }
    }
}
