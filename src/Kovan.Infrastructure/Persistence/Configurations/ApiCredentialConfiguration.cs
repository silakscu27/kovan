using Kovan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kovan.Infrastructure.Persistence.Configurations;

public sealed class ApiCredentialConfiguration
    : IEntityTypeConfiguration<ApiCredential>
{
    public void Configure(
        EntityTypeBuilder<ApiCredential> builder)
    {
        builder.ToTable("api_credentials", table =>
        {
            table.HasCheckConstraint(
                "ck_api_credentials_key_hash_length",
                "octet_length(key_hash) = 32");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.ClientApplicationId)
            .HasColumnName("client_application_id")
            .IsRequired();

        builder.Property(x => x.KeyIdentifier)
            .HasColumnName("key_identifier")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.KeyHash)
            .HasColumnName("key_hash")
            .HasColumnType("bytea")
            .HasField("_keyHash")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasIndex(x => x.KeyIdentifier)
            .IsUnique();

        builder.HasOne<ClientApplication>()
            .WithMany()
            .HasForeignKey(x => x.ClientApplicationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}