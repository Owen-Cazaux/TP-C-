using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    public class JobEntity : IDbEntity
    {
        // Id, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy : imposés par IDbEntity

        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public string Name { get; set; } = "";
    }
    public class JobRepository : DbRepository<JobEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // à compléter
            var entity = modelBuilder.Entity<JobEntity>();
            entity.Property(j => j.Name).IsRequired().HasMaxLength(30);
            entity.HasIndex(j => j.Name).IsUnique();
        }
    }
}
