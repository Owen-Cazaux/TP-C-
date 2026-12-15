using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    // Rpg.Core/Caracteristiques.cs
    public struct Characteristic
    {
        public int Strength        { get; set; }
        public int Dexterity    { get; set; }
        public int Constitution { get; set; }
        public int Intelligence { get; set; }
        public int Wisdom { get; set; }
        public int Charisma { get; set; } 

        // Division entière : 7 donne -2, 15 donne +2
        public static int Modifier(int value) => value / 2 - 5;

        public static Characteristic All(int value) => new Characteristic
        {
            Strength = value,
            Dexterity = value,
            Constitution = value,
            Intelligence = value,
            Wisdom = value,
            Charisma = value
        };

        public const int ModifierMin = -5;
        public const int ModifierMax = 5;

        public static void HasModifierRange<E>(ModelBuilder modelBuilder) where E : class, IDbCarac
        {
            var entity = modelBuilder.Entity<E>();
            var table = entity.Metadata.GetTableName(); // T_RACE, déjà fixé par DbRepository<E>
            entity.ToTable(t =>
            {
                // à compléter pour les cinq autres (une boucle sur un tableau de noms, avec nameof)
                var names = new[] { nameof(Strength), nameof(Dexterity), nameof(Constitution), nameof(Intelligence), nameof(Wisdom), nameof(Charisma) };
                foreach (var name in names)
                {
                    t.HasCheckConstraint($"CK_{table}_Carac_{name}",
                                         $"\"Carac_{name}\" BETWEEN {ModifierMin} AND {ModifierMax}");
                }
            });
        }

        public static void OnModelCreating<E>(ModelBuilder modelBuilder) where E : class, IDbCarac
        {
            modelBuilder.Entity<E>(builder =>
            {
                builder.ComplexProperty(c => c.Characteristics, caracBuilder =>
                {
                    caracBuilder.Property(a => a.Strength).HasColumnName("Carac_" + nameof(Characteristic.Strength));
                    caracBuilder.Property(a => a.Dexterity).HasColumnName("Carac_" + nameof(Characteristic.Dexterity));
                    caracBuilder.Property(a => a.Constitution).HasColumnName("Carac_" + nameof(Characteristic.Constitution));
                    caracBuilder.Property(a => a.Intelligence).HasColumnName("Carac_" + nameof(Characteristic.Intelligence));
                    caracBuilder.Property(a => a.Wisdom).HasColumnName("Carac_" + nameof(Characteristic.Wisdom));
                    caracBuilder.Property(a => a.Charisma).HasColumnName("Carac_" + nameof(Characteristic.Charisma));
                });
            });
        }
    }
}
