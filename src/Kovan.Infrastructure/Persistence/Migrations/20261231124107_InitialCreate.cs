using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kovan.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "client_applications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    can_submit_jobs = table.Column<bool>(type: "boolean", nullable: false),
                    can_read_jobs = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_applications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "api_credentials",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    client_application_id = table.Column<Guid>(type: "uuid", nullable: false),
                    key_identifier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    key_hash = table.Column<byte[]>(type: "bytea", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_api_credentials", x => x.id);
                    table.CheckConstraint("ck_api_credentials_key_hash_length", "octet_length(key_hash) = 32");
                    table.ForeignKey(
                        name: "FK_api_credentials_client_applications_client_application_id",
                        column: x => x.client_application_id,
                        principalTable: "client_applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_application_handlers",
                columns: table => new
                {
                    client_application_id = table.Column<Guid>(type: "uuid", nullable: false),
                    handler_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_application_handlers", x => new { x.client_application_id, x.handler_key });
                    table.ForeignKey(
                        name: "FK_client_application_handlers_client_applications_client_appl~",
                        column: x => x.client_application_id,
                        principalTable: "client_applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "job_definitions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    client_application_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    handler_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    timeout_seconds = table.Column<int>(type: "integer", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    next_occurrence_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    retry_backoff_multiplier = table.Column<decimal>(type: "numeric", nullable: false),
                    retry_initial_delay = table.Column<TimeSpan>(type: "interval", nullable: false),
                    retry_jitter_ratio = table.Column<decimal>(type: "numeric", nullable: false),
                    retry_max_attempts = table.Column<int>(type: "integer", nullable: false),
                    retry_maximum_delay = table.Column<TimeSpan>(type: "interval", nullable: false),
                    cron_expression = table.Column<string>(type: "text", nullable: true),
                    run_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    schedule_type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_job_definitions", x => x.id);
                    table.UniqueConstraint("AK_job_definitions_client_application_id_id", x => new { x.client_application_id, x.id });
                    table.CheckConstraint("ck_job_definitions_retry_delays", "retry_initial_delay > interval '0 seconds'\r\nAND retry_maximum_delay >= retry_initial_delay");
                    table.CheckConstraint("ck_job_definitions_retry_jitter", "retry_jitter_ratio BETWEEN 0 AND 0.20");
                    table.CheckConstraint("ck_job_definitions_retry_max_attempts", "retry_max_attempts BETWEEN 1 AND 10");
                    table.CheckConstraint("ck_job_definitions_retry_multiplier", "retry_backoff_multiplier >= 1");
                    table.CheckConstraint("ck_job_definitions_schedule", "(schedule_type = 'Immediate'\r\n    AND run_at_utc IS NULL\r\n    AND cron_expression IS NULL\r\n    AND next_occurrence_at_utc IS NULL)\r\nOR\r\n(schedule_type = 'Delayed'\r\n    AND run_at_utc IS NOT NULL\r\n    AND run_at_utc > created_at_utc\r\n    AND cron_expression IS NULL\r\n    AND next_occurrence_at_utc IS NULL)\r\nOR\r\n(schedule_type = 'Recurring'\r\n    AND run_at_utc IS NULL\r\n    AND cron_expression IS NOT NULL\r\n    AND next_occurrence_at_utc IS NOT NULL\r\n    AND next_occurrence_at_utc > created_at_utc)");
                    table.CheckConstraint("ck_job_definitions_timeout", "timeout_seconds BETWEEN 1 AND 3600");
                    table.ForeignKey(
                        name: "FK_job_definitions_client_applications_client_application_id",
                        column: x => x.client_application_id,
                        principalTable: "client_applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "job_executions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurrence_key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    scheduled_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    queued_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    dispatch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ownership_version = table.Column<long>(type: "bigint", nullable: false),
                    lease_expires_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    started_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    next_retry_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    snapshot_handler_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    snapshot_payload = table.Column<string>(type: "jsonb", nullable: false),
                    snapshot_timeout_seconds = table.Column<int>(type: "integer", nullable: false),
                    snapshot_retry_backoff_multiplier = table.Column<decimal>(type: "numeric", nullable: false),
                    snapshot_retry_initial_delay = table.Column<TimeSpan>(type: "interval", nullable: false),
                    snapshot_retry_jitter_ratio = table.Column<decimal>(type: "numeric", nullable: false),
                    snapshot_retry_max_attempts = table.Column<int>(type: "integer", nullable: false),
                    snapshot_retry_maximum_delay = table.Column<TimeSpan>(type: "interval", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_job_executions", x => x.id);
                    table.CheckConstraint("ck_job_executions_attempt_count", "attempt_count BETWEEN 0 AND snapshot_retry_max_attempts");
                    table.CheckConstraint("ck_job_executions_completion", "(status IN ('Succeeded', 'Failed', 'Skipped')\r\n    AND completed_at_utc IS NOT NULL)\r\nOR\r\n(status NOT IN ('Succeeded', 'Failed', 'Skipped')\r\n    AND completed_at_utc IS NULL)");
                    table.CheckConstraint("ck_job_executions_ownership", "(status = 'Running'\r\n    AND owner_id IS NOT NULL\r\n    AND lease_expires_at_utc IS NOT NULL)\r\nOR\r\n(status <> 'Running'\r\n    AND owner_id IS NULL\r\n    AND lease_expires_at_utc IS NULL)");
                    table.CheckConstraint("ck_job_executions_ownership_version", "ownership_version >= attempt_count");
                    table.CheckConstraint("ck_job_executions_retry_time", "(status = 'RetryScheduled'\r\n    AND next_retry_at_utc IS NOT NULL)\r\nOR\r\n(status <> 'RetryScheduled'\r\n    AND next_retry_at_utc IS NULL)");
                    table.CheckConstraint("ck_job_executions_snapshot_policy", "snapshot_retry_max_attempts BETWEEN 1 AND 10\r\nAND snapshot_retry_initial_delay > interval '0 seconds'\r\nAND snapshot_retry_maximum_delay\r\n    >= snapshot_retry_initial_delay\r\nAND snapshot_retry_backoff_multiplier >= 1\r\nAND snapshot_retry_jitter_ratio BETWEEN 0 AND 0.20\r\nAND snapshot_timeout_seconds BETWEEN 1 AND 3600");
                    table.CheckConstraint("ck_job_executions_status", "status IN (\r\n    'Scheduled',\r\n    'Queued',\r\n    'Running',\r\n    'RetryScheduled',\r\n    'RecoveryRequired',\r\n    'Succeeded',\r\n    'Failed',\r\n    'Skipped'\r\n)");
                    table.CheckConstraint("ck_job_executions_time_order", "(started_at_utc IS NULL\r\n    OR started_at_utc >= scheduled_at_utc)\r\nAND\r\n(completed_at_utc IS NULL\r\n    OR completed_at_utc >= scheduled_at_utc)\r\nAND\r\n(started_at_utc IS NULL\r\n    OR completed_at_utc IS NULL\r\n    OR completed_at_utc >= started_at_utc)");
                    table.ForeignKey(
                        name: "FK_job_executions_job_definitions_job_definition_id",
                        column: x => x.job_definition_id,
                        principalTable: "job_definitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "execution_attempts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    execution_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attempt_number = table.Column<int>(type: "integer", nullable: false),
                    worker_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ownership_version = table.Column<long>(type: "bigint", nullable: false),
                    claimed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    started_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ended_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    error_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    sanitized_error = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_execution_attempts", x => x.id);
                    table.CheckConstraint("ck_execution_attempts_completion", "(status = 'Claimed'\r\n    AND ended_at_utc IS NULL\r\n    AND error_code IS NULL\r\n    AND sanitized_error IS NULL)\r\nOR\r\n(status = 'Succeeded'\r\n    AND started_at_utc IS NOT NULL\r\n    AND ended_at_utc IS NOT NULL\r\n    AND error_code IS NULL\r\n    AND sanitized_error IS NULL)\r\nOR\r\n(status IN ('Failed', 'Uncertain')\r\n    AND ended_at_utc IS NOT NULL\r\n    AND error_code IS NOT NULL\r\n    AND btrim(error_code) <> '')");
                    table.CheckConstraint("ck_execution_attempts_number", "attempt_number > 0");
                    table.CheckConstraint("ck_execution_attempts_ownership_version", "ownership_version > 0");
                    table.CheckConstraint("ck_execution_attempts_status", "status IN (\r\n    'Claimed',\r\n    'Succeeded',\r\n    'Failed',\r\n    'Uncertain'\r\n)");
                    table.CheckConstraint("ck_execution_attempts_time_order", "(started_at_utc IS NULL\r\n    OR started_at_utc >= claimed_at_utc)\r\nAND\r\n(ended_at_utc IS NULL\r\n    OR ended_at_utc >= claimed_at_utc)\r\nAND\r\n(started_at_utc IS NULL\r\n    OR ended_at_utc IS NULL\r\n    OR ended_at_utc >= started_at_utc)");
                    table.ForeignKey(
                        name: "FK_execution_attempts_job_executions_execution_id",
                        column: x => x.execution_id,
                        principalTable: "job_executions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_api_credentials_client_application_id",
                table: "api_credentials",
                column: "client_application_id");

            migrationBuilder.CreateIndex(
                name: "IX_api_credentials_key_identifier",
                table: "api_credentials",
                column: "key_identifier",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_execution_attempts_execution_id_attempt_number",
                table: "execution_attempts",
                columns: new[] { "execution_id", "attempt_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_job_definitions_next_occurrence_at_utc_id",
                table: "job_definitions",
                columns: new[] { "next_occurrence_at_utc", "id" },
                filter: "schedule_type = 'Recurring'");

            migrationBuilder.CreateIndex(
                name: "IX_job_executions_job_definition_id_occurrence_key",
                table: "job_executions",
                columns: new[] { "job_definition_id", "occurrence_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_job_executions_job_definition_id_scheduled_at_utc_id",
                table: "job_executions",
                columns: new[] { "job_definition_id", "scheduled_at_utc", "id" },
                descending: new[] { false, true, true });

            migrationBuilder.CreateIndex(
                name: "IX_job_executions_lease_expires_at_utc_id",
                table: "job_executions",
                columns: new[] { "lease_expires_at_utc", "id" },
                filter: "status = 'Running'");

            migrationBuilder.CreateIndex(
                name: "IX_job_executions_next_retry_at_utc_id",
                table: "job_executions",
                columns: new[] { "next_retry_at_utc", "id" },
                filter: "status = 'RetryScheduled'");

            migrationBuilder.CreateIndex(
                name: "IX_job_executions_scheduled_at_utc_id",
                table: "job_executions",
                columns: new[] { "scheduled_at_utc", "id" },
                filter: "status = 'Scheduled'");

            migrationBuilder.CreateIndex(
                name: "ux_job_executions_active_definition",
                table: "job_executions",
                column: "job_definition_id",
                unique: true,
                filter: "status IN (\r\n    'Queued',\r\n    'Running',\r\n    'RetryScheduled',\r\n    'RecoveryRequired'\r\n)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "api_credentials");

            migrationBuilder.DropTable(
                name: "client_application_handlers");

            migrationBuilder.DropTable(
                name: "execution_attempts");

            migrationBuilder.DropTable(
                name: "job_executions");

            migrationBuilder.DropTable(
                name: "job_definitions");

            migrationBuilder.DropTable(
                name: "client_applications");
        }
    }
}
