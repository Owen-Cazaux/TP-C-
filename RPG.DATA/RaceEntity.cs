using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    public class RaceEntity : IDbCarac
    {
        // Id, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy : imposés par IDbEntity

        public int Id { get; set; }

        public Characteristic Characteristics { get; set; } = Characteristic.All(0);

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public string Name { get; set; } = "";
    }
    public class RaceRepository : DbRepository<RaceEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // à compléter
            Characteristic.OnModelCreating<RaceEntity>(modelBuilder);
            Characteristic.HasModifierRange<RaceEntity>(modelBuilder);
            var entity = modelBuilder.Entity<RaceEntity>();
            entity.Property(r => r.Name).IsRequired().HasMaxLength(30);
            entity.HasIndex(r => r  .Name).IsUnique();
        }
    }
}
