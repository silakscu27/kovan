using Kovan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kovan.Infrastructure.Persistence.Configurations;

public sealed class JobDefinitionConfiguration
    : IEntityTypeConfiguration<JobDefinition>
{
    public void Configure(
        EntityTypeBuilder<JobDefinition> builder)
    {
        builder.ToTable("job_definitions", table =>
        {
            table.HasCheckConstraint(
                "ck_job_definitions_timeout",
                "timeout_seconds BETWEEN 1 AND 3600");

            table.HasCheckConstraint(
                "ck_job_definitions_retry_max_attempts",
                "retry_max_attempts BETWEEN 1 AND 10");

            table.HasCheckConstraint(
                "ck_job_definitions_retry_delays",
                """
                retry_initial_delay > interval '0 seconds'
                AND retry_maximum_delay >= retry_initial_delay
                """);

            table.HasCheckConstraint(
                "ck_job_definitions_retry_multiplier",
                "retry_backoff_multiplier >= 1");

            table.HasCheckConstraint(
                "ck_job_definitions_retry_jitter",
                "retry_jitter_ratio BETWEEN 0 AND 0.20");

            table.HasCheckConstraint(
                "ck_job_definitions_schedule",
                """
                (schedule_type = 'Immediate'
                    AND run_at_utc IS NULL
                    AND cron_expression IS NULL
                    AND next_occurrence_at_utc IS NULL)
                OR
                (schedule_type = 'Delayed'
                    AND run_at_utc IS NOT NULL
                    AND run_at_utc > created_at_utc
                    AND cron_expression IS NULL
                    AND next_occurrence_at_utc IS NULL)
                OR
                (schedule_type = 'Recurring'
                    AND run_at_utc IS NULL
                    AND cron_expression IS NOT NULL
                    AND next_occurrence_at_utc IS NOT NULL
                    AND next_occurrence_at_utc > created_at_utc)
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.ClientApplicationId)
            .HasColumnName("client_application_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.HandlerKey)
            .HasColumnName("handler_key")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Payload)
            .HasColumnName("payload")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.TimeoutSeconds)
            .HasColumnName("timeout_seconds")
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(x => x.NextOccurrenceAtUtc)
            .HasColumnName("next_occurrence_at_utc")
            .HasColumnType("timestamp with time zone");

        ConfigureSchedule(builder);

        ConfigureRetryPolicy(builder);

        builder.HasOne<ClientApplication>()
            .WithMany()
            .HasForeignKey(x => x.ClientApplicationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasAlternateKey(x => new
        {
            x.ClientApplicationId,
            x.Id
        });

        builder.HasIndex(x => new
        {
            x.NextOccurrenceAtUtc,
            x.Id
        })
        .HasFilter("schedule_type = 'Recurring'");
    }

    private static void ConfigureSchedule(
        EntityTypeBuilder<JobDefinition> builder)
    {
        builder.ComplexProperty(x => x.Schedule, schedule =>
        {
            schedule.IsRequired();

            schedule.Property(x => x.Type)
                .HasColumnName("schedule_type")
                .HasConversion<string>()
                .HasMaxLength(16)
                .IsRequired();

            schedule.Property(x => x.RunAtUtc)
                .HasColumnName("run_at_utc")
                .HasColumnType("timestamp with time zone");

            schedule.Property(x => x.CronExpression)
                .HasColumnName("cron_expression")
                .HasColumnType("text");
        });
    }

    private static void ConfigureRetryPolicy(
        EntityTypeBuilder<JobDefinition> builder)
    {
        builder.ComplexProperty(x => x.RetryPolicy, policy =>
        {
            policy.IsRequired();

            policy.Property(x => x.MaxAttempts)
                .HasColumnName("retry_max_attempts")
                .IsRequired();

            policy.Property(x => x.InitialDelay)
                .HasColumnName("retry_initial_delay")
                .HasColumnType("interval")
                .IsRequired();

            policy.Property(x => x.BackoffMultiplier)
                .HasColumnName("retry_backoff_multiplier")
                .HasColumnType("numeric")
                .IsRequired();

            policy.Property(x => x.MaximumDelay)
                .HasColumnName("retry_maximum_delay")
                .HasColumnType("interval")
                .IsRequired();

            policy.Property(x => x.JitterRatio)
                .HasColumnName("retry_jitter_ratio")
                .HasColumnType("numeric")
                .IsRequired();
        });
    }
}