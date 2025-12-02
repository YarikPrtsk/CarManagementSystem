using Dealership.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Infrastructure.Persistence.Configurations
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.HasKey(c => c.Id);

            // Налаштування Vin (Value Object)
            builder.Property(c => c.VinValue)
                .HasColumnName("Vin")
                .IsRequired()
                .HasMaxLength(17);

            builder.HasIndex(c => c.VinValue)
                .IsUnique();

            // Налаштування Money (Owned Entity/Value Object)
            builder.OwnsOne(c => c.BasePrice, priceBuilder =>
            {
                priceBuilder.Property(m => m.Amount)
                    .HasColumnType("decimal(18, 2)")
                    .IsRequired();

                priceBuilder.Property(m => m.Currency)
                    .HasMaxLength(3)
                    .IsRequired();
            });

            // Налаштування Enums
            builder.Property(c => c.Color)
                .HasConversion<string>() // Зберігаємо як рядок
                .HasMaxLength(20);

            builder.Property(c => c.Transmission)
                .HasConversion<string>() // Зберігаємо як рядок
                .HasMaxLength(20);

            // Мапінг IsAvailable (простий булевий стан)
            builder.Property(c => c.IsAvailable)
                   .IsRequired();
        }
    }
}
