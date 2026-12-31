using Kovan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kovan.Infrastructure.Persistence.Configurations;

public sealed class ApplicationHandlerConfiguration
    : IEntityTypeConfiguration<ApplicationHandler>
{
    public void Configure(
        EntityTypeBuilder<ApplicationHandler> builder)
    {
        builder.ToTable("client_application_handlers");

        builder.HasKey(x => new
        {
            x.ClientApplicationId,
            x.HandlerKey
        });

        builder.Property(x => x.ClientApplicationId)
            .HasColumnName("client_application_id");

        builder.Property(x => x.HandlerKey)
            .HasColumnName("handler_key")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasOne<ClientApplication>()
            .WithMany()
            .HasForeignKey(x => x.ClientApplicationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}