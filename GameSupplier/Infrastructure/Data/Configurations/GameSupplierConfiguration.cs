using GameSupplier.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using GameSupplierEntity = GameSupplier.Domain.Entities.GameSupplier;

namespace GameSupplier.Infrastructure.Data.Configurations;

public class GameSupplierConfiguration : IEntityTypeConfiguration<GameSupplierEntity>
{
    public void Configure(EntityTypeBuilder<GameSupplierEntity> builder)
    {
        builder.ToTable("game_suppliers");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.WebsiteUrl)
            .HasColumnName("website_url")
            .HasMaxLength(500);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone");

        builder.HasIndex(x => x.IsActive)
            .HasDatabaseName("ix_game_suppliers_is_active");

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasDatabaseName("ux_game_suppliers_name");
    }
}

