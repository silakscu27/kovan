using Kovan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kovan.Infrastructure.Persistence.Configurations;

public sealed class ExecutionAttemptConfiguration
    : IEntityTypeConfiguration<ExecutionAttempt>
{
    public void Configure(
        EntityTypeBuilder<ExecutionAttempt> builder)
    {
        builder.ToTable("execution_attempts", table =>
        {
            table.HasCheckConstraint(
                "ck_execution_attempts_number",
                "attempt_number > 0");

            table.HasCheckConstraint(
                "ck_execution_attempts_ownership_version",
                "ownership_version > 0");

            table.HasCheckConstraint(
                "ck_execution_attempts_status",
                """
                status IN (
                    'Claimed',
                    'Succeeded',
                    'Failed',
                    'Uncertain'
                )
                """);

            table.HasCheckConstraint(
                "ck_execution_attempts_time_order",
                """
                (started_at_utc IS NULL
                    OR started_at_utc >= claimed_at_utc)
                AND
                (ended_at_utc IS NULL
                    OR ended_at_utc >= claimed_at_utc)
                AND
                (started_at_utc IS NULL
                    OR ended_at_utc IS NULL
                    OR ended_at_utc >= started_at_utc)
                """);

            table.HasCheckConstraint(
                "ck_execution_attempts_completion",
                """
                (status = 'Claimed'
                    AND ended_at_utc IS NULL
                    AND error_code IS NULL
                    AND sanitized_error IS NULL)
                OR
                (status = 'Succeeded'
                    AND started_at_utc IS NOT NULL
                    AND ended_at_utc IS NOT NULL
                    AND error_code IS NULL
                    AND sanitized_error IS NULL)
                OR
                (status IN ('Failed', 'Uncertain')
                    AND ended_at_utc IS NOT NULL
                    AND error_code IS NOT NULL
                    AND btrim(error_code) <> '')
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.ExecutionId)
            .HasColumnName("execution_id")
            .IsRequired();

        builder.Property(x => x.AttemptNumber)
            .HasColumnName("attempt_number")
            .IsRequired();

        builder.Property(x => x.WorkerId)
            .HasColumnName("worker_id")
            .IsRequired();

        builder.Property(x => x.OwnershipVersion)
            .HasColumnName("ownership_version")
            .IsRequired();

        builder.Property(x => x.ClaimedAtUtc)
            .HasColumnName("claimed_at_utc")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(x => x.StartedAtUtc)
            .HasColumnName("started_at_utc")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.EndedAtUtc)
            .HasColumnName("ended_at_utc")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.ErrorCode)
            .HasColumnName("error_code")
            .HasMaxLength(100);

        builder.Property(x => x.SanitizedError)
            .HasColumnName("sanitized_error")
            .HasMaxLength(500);

        builder.HasIndex(x => new
        {
            x.ExecutionId,
            x.AttemptNumber
        })
        .IsUnique();

        builder.HasOne<JobExecution>()
            .WithMany()
            .HasForeignKey(x => x.ExecutionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}