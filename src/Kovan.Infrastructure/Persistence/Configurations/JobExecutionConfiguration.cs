using Kovan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kovan.Infrastructure.Persistence.Configurations;

public sealed class JobExecutionConfiguration
    : IEntityTypeConfiguration<JobExecution>
{
    public void Configure(
        EntityTypeBuilder<JobExecution> builder)
    {
        builder.ToTable("job_executions", table =>
        {
            table.HasCheckConstraint(
                "ck_job_executions_status",
                """
                status IN (
                    'Scheduled',
                    'Queued',
                    'Running',
                    'RetryScheduled',
                    'RecoveryRequired',
                    'Succeeded',
                    'Failed',
                    'Skipped'
                )
                """);

            table.HasCheckConstraint(
                "ck_job_executions_attempt_count",
                "attempt_count BETWEEN 0 AND snapshot_retry_max_attempts");

            table.HasCheckConstraint(
                "ck_job_executions_ownership_version",
                "ownership_version >= attempt_count");

            table.HasCheckConstraint(
                "ck_job_executions_ownership",
                """
                (status = 'Running'
                    AND owner_id IS NOT NULL
                    AND lease_expires_at_utc IS NOT NULL)
                OR
                (status <> 'Running'
                    AND owner_id IS NULL
                    AND lease_expires_at_utc IS NULL)
                """);

            table.HasCheckConstraint(
                "ck_job_executions_retry_time",
                """
                (status = 'RetryScheduled'
                    AND next_retry_at_utc IS NOT NULL)
                OR
                (status <> 'RetryScheduled'
                    AND next_retry_at_utc IS NULL)
                """);

            table.HasCheckConstraint(
                "ck_job_executions_completion",
                """
                (status IN ('Succeeded', 'Failed', 'Skipped')
                    AND completed_at_utc IS NOT NULL)
                OR
                (status NOT IN ('Succeeded', 'Failed', 'Skipped')
                    AND completed_at_utc IS NULL)
                """);

            table.HasCheckConstraint(
                "ck_job_executions_time_order",
                """
                (started_at_utc IS NULL
                    OR started_at_utc >= scheduled_at_utc)
                AND
                (completed_at_utc IS NULL
                    OR completed_at_utc >= scheduled_at_utc)
                AND
                (started_at_utc IS NULL
                    OR completed_at_utc IS NULL
                    OR completed_at_utc >= started_at_utc)
                """);

            table.HasCheckConstraint(
                "ck_job_executions_snapshot_policy",
                """
                snapshot_retry_max_attempts BETWEEN 1 AND 10
                AND snapshot_retry_initial_delay > interval '0 seconds'
                AND snapshot_retry_maximum_delay
                    >= snapshot_retry_initial_delay
                AND snapshot_retry_backoff_multiplier >= 1
                AND snapshot_retry_jitter_ratio BETWEEN 0 AND 0.20
                AND snapshot_timeout_seconds BETWEEN 1 AND 3600
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.JobDefinitionId)
            .HasColumnName("job_definition_id")
            .IsRequired();

        builder.Property(x => x.OccurrenceKey)
            .HasColumnName("occurrence_key")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.ScheduledAtUtc)
            .HasColumnName("scheduled_at_utc")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(x => x.QueuedAtUtc)
            .HasColumnName("queued_at_utc");

        builder.Property(x => x.StartedAtUtc)
            .HasColumnName("started_at_utc");

        builder.Property(x => x.CompletedAtUtc)
            .HasColumnName("completed_at_utc");

        builder.Property(x => x.NextRetryAtUtc)
            .HasColumnName("next_retry_at_utc");

        builder.Property(x => x.DispatchId)
            .HasColumnName("dispatch_id");

        builder.Property(x => x.AttemptCount)
            .HasColumnName("attempt_count")
            .IsRequired();

        builder.Property(x => x.OwnerId)
            .HasColumnName("owner_id");

        builder.Property(x => x.OwnershipVersion)
            .HasColumnName("ownership_version")
            .IsRequired();

        builder.Property(x => x.LeaseExpiresAtUtc)
            .HasColumnName("lease_expires_at_utc");

        ConfigureSnapshot(builder);

        ConfigureIndexes(builder);

        builder.HasOne<JobDefinition>()
            .WithMany()
            .HasForeignKey(x => x.JobDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureSnapshot(
        EntityTypeBuilder<JobExecution> builder)
    {
        builder.ComplexProperty(x => x.Snapshot, snapshot =>
        {
            snapshot.IsRequired();

            snapshot.Property(x => x.HandlerKey)
                .HasColumnName("snapshot_handler_key")
                .HasMaxLength(100)
                .IsRequired();

            snapshot.Property(x => x.Payload)
                .HasColumnName("snapshot_payload")
                .HasColumnType("jsonb")
                .IsRequired();

            snapshot.Property(x => x.TimeoutSeconds)
                .HasColumnName("snapshot_timeout_seconds")
                .IsRequired();

            snapshot.ComplexProperty(x => x.RetryPolicy, policy =>
            {
                policy.IsRequired();

                policy.Property(x => x.MaxAttempts)
                    .HasColumnName("snapshot_retry_max_attempts");

                policy.Property(x => x.InitialDelay)
                    .HasColumnName("snapshot_retry_initial_delay")
                    .HasColumnType("interval");

                policy.Property(x => x.BackoffMultiplier)
                    .HasColumnName("snapshot_retry_backoff_multiplier")
                    .HasColumnType("numeric");

                policy.Property(x => x.MaximumDelay)
                    .HasColumnName("snapshot_retry_maximum_delay")
                    .HasColumnType("interval");

                policy.Property(x => x.JitterRatio)
                    .HasColumnName("snapshot_retry_jitter_ratio")
                    .HasColumnType("numeric");
            });
        });
    }

    private static void ConfigureIndexes(
        EntityTypeBuilder<JobExecution> builder)
    {
        builder.HasIndex(x => new
        {
            x.JobDefinitionId,
            x.OccurrenceKey
        })
        .IsUnique();

        builder.HasIndex(x => x.JobDefinitionId)
            .HasDatabaseName("ux_job_executions_active_definition")
            .IsUnique()
            .HasFilter(
                """
                status IN (
                    'Queued',
                    'Running',
                    'RetryScheduled',
                    'RecoveryRequired'
                )
                """);

        builder.HasIndex(x => new
        {
            x.JobDefinitionId,
            x.ScheduledAtUtc,
            x.Id
        })
        .IsDescending(false, true, true);

        builder.HasIndex(x => new
        {
            x.ScheduledAtUtc,
            x.Id
        })
        .HasFilter("status = 'Scheduled'");

        builder.HasIndex(x => new
        {
            x.NextRetryAtUtc,
            x.Id
        })
        .HasFilter("status = 'RetryScheduled'");

        builder.HasIndex(x => new
        {
            x.LeaseExpiresAtUtc,
            x.Id
        })
        .HasFilter("status = 'Running'");
    }
}