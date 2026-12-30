using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianLegal.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CompleteRemainingModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "availability_slots",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LawyerId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    TimeZone = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    IsBooked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_availability_slots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "contacts",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ContactType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Category = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Phone = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    Organization = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contacts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "draft_templates",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    LanguageCode = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_draft_templates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "evidence_records",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CaseId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    EvidenceType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    AccessLevel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidence_records", x => x.Id);
                    table.ForeignKey(
                        name: "FK_evidence_records_cases_CaseId",
                        column: x => x.CaseId,
                        principalSchema: "legal",
                        principalTable: "cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "notification_preferences",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Channel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification_preferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Body = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Channel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DeliveryStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ReadAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "research_projects",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    LegalDomain = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_research_projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "system_configurations",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Value = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_configurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tasks",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Priority = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CaseId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tasks_cases_CaseId",
                        column: x => x.CaseId,
                        principalSchema: "legal",
                        principalTable: "cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "appointments",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LawyerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    AvailabilitySlotId = table.Column<Guid>(type: "uuid", nullable: true),
                    StartAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    TimeZone = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CancellationReason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_appointments_availability_slots_AvailabilitySlotId",
                        column: x => x.AvailabilitySlotId,
                        principalSchema: "legal",
                        principalTable: "availability_slots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "contact_notes",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contact_notes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_contact_notes_contacts_ContactId",
                        column: x => x.ContactId,
                        principalSchema: "legal",
                        principalTable: "contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "evidence_activities",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EvidenceRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Details = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidence_activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_evidence_activities_evidence_records_EvidenceRecordId",
                        column: x => x.EvidenceRecordId,
                        principalSchema: "legal",
                        principalTable: "evidence_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evidence_chain_of_custody",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EvidenceRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidence_chain_of_custody", x => x.Id);
                    table.ForeignKey(
                        name: "FK_evidence_chain_of_custody_evidence_records_EvidenceRecordId",
                        column: x => x.EvidenceRecordId,
                        principalSchema: "legal",
                        principalTable: "evidence_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evidence_files",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EvidenceRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ChecksumSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UploadedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UploadedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidence_files", x => x.Id);
                    table.ForeignKey(
                        name: "FK_evidence_files_evidence_records_EvidenceRecordId",
                        column: x => x.EvidenceRecordId,
                        principalSchema: "legal",
                        principalTable: "evidence_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "evidence_metadata",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EvidenceRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    AddedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    AddedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidence_metadata", x => x.Id);
                    table.ForeignKey(
                        name: "FK_evidence_metadata_evidence_records_EvidenceRecordId",
                        column: x => x.EvidenceRecordId,
                        principalSchema: "legal",
                        principalTable: "evidence_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "evidence_permissions",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EvidenceRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    GrantedToUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccessLevel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    GrantedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    GrantedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidence_permissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_evidence_permissions_evidence_records_EvidenceRecordId",
                        column: x => x.EvidenceRecordId,
                        principalSchema: "legal",
                        principalTable: "evidence_records",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "research_queries",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ResearchProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    QueryText = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Filters = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_research_queries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_research_queries_research_projects_ResearchProjectId",
                        column: x => x.ResearchProjectId,
                        principalSchema: "legal",
                        principalTable: "research_projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "research_sessions",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ResearchProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_research_sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_research_sessions_research_projects_ResearchProjectId",
                        column: x => x.ResearchProjectId,
                        principalSchema: "legal",
                        principalTable: "research_projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "saved_references",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResearchProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Citation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saved_references", x => x.Id);
                    table.ForeignKey(
                        name: "FK_saved_references_research_projects_ResearchProjectId",
                        column: x => x.ResearchProjectId,
                        principalSchema: "legal",
                        principalTable: "research_projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "configuration_changes",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SystemConfigurationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    PreviousValue = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    NewValue = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ChangedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuration_changes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_configuration_changes_system_configurations_SystemConfigura~",
                        column: x => x.SystemConfigurationId,
                        principalSchema: "legal",
                        principalTable: "system_configurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "task_activities",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TaskItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Details = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_task_activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_task_activities_tasks_TaskItemId",
                        column: x => x.TaskItemId,
                        principalSchema: "legal",
                        principalTable: "tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "task_assignments",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TaskItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_task_assignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_task_assignments_tasks_TaskItemId",
                        column: x => x.TaskItemId,
                        principalSchema: "legal",
                        principalTable: "tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "appointment_participants",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appointment_participants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_appointment_participants_appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "legal",
                        principalTable: "appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "research_results",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ResearchSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Source = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Citation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Snippet = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Score = table.Column<double>(type: "double precision", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_research_results", x => x.Id);
                    table.ForeignKey(
                        name: "FK_research_results_research_sessions_ResearchSessionId",
                        column: x => x.ResearchSessionId,
                        principalSchema: "legal",
                        principalTable: "research_sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "draft_documents",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CurrentVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_draft_documents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "draft_versions",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DraftDocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    ChangeNote = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_draft_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_draft_versions_draft_documents_DraftDocumentId",
                        column: x => x.DraftDocumentId,
                        principalSchema: "legal",
                        principalTable: "draft_documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_appointment_participants_AppointmentId",
                schema: "legal",
                table: "appointment_participants",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_appointments_AvailabilitySlotId",
                schema: "legal",
                table: "appointments",
                column: "AvailabilitySlotId");

            migrationBuilder.CreateIndex(
                name: "IX_appointments_ClientId",
                schema: "legal",
                table: "appointments",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_appointments_LawyerId_StartAt",
                schema: "legal",
                table: "appointments",
                columns: new[] { "LawyerId", "StartAt" });

            migrationBuilder.CreateIndex(
                name: "IX_appointments_Status",
                schema: "legal",
                table: "appointments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_availability_slots_LawyerId_StartAt",
                schema: "legal",
                table: "availability_slots",
                columns: new[] { "LawyerId", "StartAt" });

            migrationBuilder.CreateIndex(
                name: "IX_configuration_changes_SystemConfigurationId",
                schema: "legal",
                table: "configuration_changes",
                column: "SystemConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_contact_notes_ContactId",
                schema: "legal",
                table: "contact_notes",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_contacts_ContactType",
                schema: "legal",
                table: "contacts",
                column: "ContactType");

            migrationBuilder.CreateIndex(
                name: "IX_contacts_OwnerId",
                schema: "legal",
                table: "contacts",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_contacts_OwnerId_Email",
                schema: "legal",
                table: "contacts",
                columns: new[] { "OwnerId", "Email" },
                unique: true,
                filter: "\"Email\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_draft_documents_CurrentVersionId",
                schema: "legal",
                table: "draft_documents",
                column: "CurrentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_draft_documents_OwnerId",
                schema: "legal",
                table: "draft_documents",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_draft_documents_Status",
                schema: "legal",
                table: "draft_documents",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_draft_versions_DraftDocumentId_VersionNumber",
                schema: "legal",
                table: "draft_versions",
                columns: new[] { "DraftDocumentId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_evidence_activities_EvidenceRecordId",
                schema: "legal",
                table: "evidence_activities",
                column: "EvidenceRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_chain_of_custody_EvidenceRecordId",
                schema: "legal",
                table: "evidence_chain_of_custody",
                column: "EvidenceRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_files_EvidenceRecordId_StorageKey",
                schema: "legal",
                table: "evidence_files",
                columns: new[] { "EvidenceRecordId", "StorageKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_evidence_metadata_EvidenceRecordId",
                schema: "legal",
                table: "evidence_metadata",
                column: "EvidenceRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_permissions_EvidenceRecordId_GrantedToUserId",
                schema: "legal",
                table: "evidence_permissions",
                columns: new[] { "EvidenceRecordId", "GrantedToUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_evidence_records_CaseId",
                schema: "legal",
                table: "evidence_records",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_records_OwnerId",
                schema: "legal",
                table: "evidence_records",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_records_Status",
                schema: "legal",
                table: "evidence_records",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_notification_preferences_UserId_Channel",
                schema: "legal",
                table: "notification_preferences",
                columns: new[] { "UserId", "Channel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notifications_CreatedAt",
                schema: "legal",
                table: "notifications",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_RecipientId_DeliveryStatus",
                schema: "legal",
                table: "notifications",
                columns: new[] { "RecipientId", "DeliveryStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_research_projects_LegalDomain",
                schema: "legal",
                table: "research_projects",
                column: "LegalDomain");

            migrationBuilder.CreateIndex(
                name: "IX_research_projects_OwnerId",
                schema: "legal",
                table: "research_projects",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_research_queries_ResearchProjectId",
                schema: "legal",
                table: "research_queries",
                column: "ResearchProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_research_results_ResearchSessionId",
                schema: "legal",
                table: "research_results",
                column: "ResearchSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_research_sessions_OwnerId",
                schema: "legal",
                table: "research_sessions",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_research_sessions_ResearchProjectId",
                schema: "legal",
                table: "research_sessions",
                column: "ResearchProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_research_sessions_StartedAt",
                schema: "legal",
                table: "research_sessions",
                column: "StartedAt");

            migrationBuilder.CreateIndex(
                name: "IX_saved_references_OwnerId",
                schema: "legal",
                table: "saved_references",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_saved_references_ResearchProjectId",
                schema: "legal",
                table: "saved_references",
                column: "ResearchProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_system_configurations_Category",
                schema: "legal",
                table: "system_configurations",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_system_configurations_Key",
                schema: "legal",
                table: "system_configurations",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_task_activities_TaskItemId",
                schema: "legal",
                table: "task_activities",
                column: "TaskItemId");

            migrationBuilder.CreateIndex(
                name: "IX_task_assignments_TaskItemId_UserId",
                schema: "legal",
                table: "task_assignments",
                columns: new[] { "TaskItemId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tasks_CaseId",
                schema: "legal",
                table: "tasks",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_tasks_DueAt",
                schema: "legal",
                table: "tasks",
                column: "DueAt");

            migrationBuilder.CreateIndex(
                name: "IX_tasks_OwnerId",
                schema: "legal",
                table: "tasks",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_tasks_Status",
                schema: "legal",
                table: "tasks",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_draft_documents_draft_versions_CurrentVersionId",
                schema: "legal",
                table: "draft_documents",
                column: "CurrentVersionId",
                principalSchema: "legal",
                principalTable: "draft_versions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_draft_documents_draft_versions_CurrentVersionId",
                schema: "legal",
                table: "draft_documents");

            migrationBuilder.DropTable(
                name: "appointment_participants",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "configuration_changes",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "contact_notes",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "draft_templates",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "evidence_activities",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "evidence_chain_of_custody",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "evidence_files",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "evidence_metadata",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "evidence_permissions",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "notification_preferences",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "notifications",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "research_queries",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "research_results",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "saved_references",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "task_activities",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "task_assignments",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "appointments",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "system_configurations",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "contacts",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "evidence_records",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "research_sessions",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "tasks",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "availability_slots",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "research_projects",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "draft_versions",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "draft_documents",
                schema: "legal");
        }
    }
}
