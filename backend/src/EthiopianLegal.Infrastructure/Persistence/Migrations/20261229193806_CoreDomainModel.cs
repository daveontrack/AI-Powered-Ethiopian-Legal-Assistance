using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianLegal.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CoreDomainModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "legal");

            migrationBuilder.CreateTable(
                name: "user_profiles",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    Role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SuspendedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    SuspensionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cases",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ClientName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    OtherParties = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Side = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Jurisdiction = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Forum = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CaseNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Stage = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    ArchivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cases_user_profiles_OwnerProfileId",
                        column: x => x.OwnerProfileId,
                        principalSchema: "legal",
                        principalTable: "user_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lawyer_licence_applications",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicantProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    LicenceNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    LicenceType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewerProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lawyer_licence_applications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_lawyer_licence_applications_user_profiles_ApplicantProfileId",
                        column: x => x.ApplicantProfileId,
                        principalSchema: "legal",
                        principalTable: "user_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lawyer_licence_applications_user_profiles_ReviewerProfileId",
                        column: x => x.ReviewerProfileId,
                        principalSchema: "legal",
                        principalTable: "user_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "case_documents",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ChecksumSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UploadedByProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    FailureReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_documents", x => x.Id);
                    table.CheckConstraint("CK_case_documents_SizeBytes", "\"SizeBytes\" > 0 AND \"SizeBytes\" <= 26214400");
                    table.ForeignKey(
                        name: "FK_case_documents_cases_CaseId",
                        column: x => x.CaseId,
                        principalSchema: "legal",
                        principalTable: "cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_case_documents_user_profiles_UploadedByProfileId",
                        column: x => x.UploadedByProfileId,
                        principalSchema: "legal",
                        principalTable: "user_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "case_legal_areas",
                schema: "legal",
                columns: table => new
                {
                    CaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalArea = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_legal_areas", x => new { x.CaseId, x.LegalArea });
                    table.ForeignKey(
                        name: "FK_case_legal_areas_cases_CaseId",
                        column: x => x.CaseId,
                        principalSchema: "legal",
                        principalTable: "cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "case_relations",
                schema: "legal",
                columns: table => new
                {
                    SourceCaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetCaseId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_relations", x => new { x.SourceCaseId, x.TargetCaseId });
                    table.CheckConstraint("CK_case_relations_DistinctCases", "\"SourceCaseId\" <> \"TargetCaseId\"");
                    table.ForeignKey(
                        name: "FK_case_relations_cases_SourceCaseId",
                        column: x => x.SourceCaseId,
                        principalSchema: "legal",
                        principalTable: "cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_case_relations_cases_TargetCaseId",
                        column: x => x.TargetCaseId,
                        principalSchema: "legal",
                        principalTable: "cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_case_documents_CaseId_Status",
                schema: "legal",
                table: "case_documents",
                columns: new[] { "CaseId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_case_documents_UploadedByProfileId",
                schema: "legal",
                table: "case_documents",
                column: "UploadedByProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_case_legal_areas_LegalArea",
                schema: "legal",
                table: "case_legal_areas",
                column: "LegalArea");

            migrationBuilder.CreateIndex(
                name: "IX_case_relations_TargetCaseId",
                schema: "legal",
                table: "case_relations",
                column: "TargetCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_cases_Jurisdiction_CaseNumber",
                schema: "legal",
                table: "cases",
                columns: new[] { "Jurisdiction", "CaseNumber" },
                unique: true,
                filter: "\"CaseNumber\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_cases_OwnerProfileId_Status",
                schema: "legal",
                table: "cases",
                columns: new[] { "OwnerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_cases_Status_UpdatedAt",
                schema: "legal",
                table: "cases",
                columns: new[] { "Status", "UpdatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_lawyer_licence_applications_ApplicantProfileId",
                schema: "legal",
                table: "lawyer_licence_applications",
                column: "ApplicantProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_lawyer_licence_applications_LicenceNumber",
                schema: "legal",
                table: "lawyer_licence_applications",
                column: "LicenceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lawyer_licence_applications_ReviewerProfileId",
                schema: "legal",
                table: "lawyer_licence_applications",
                column: "ReviewerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_lawyer_licence_applications_Status_SubmittedAt",
                schema: "legal",
                table: "lawyer_licence_applications",
                columns: new[] { "Status", "SubmittedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_user_profiles_Email",
                schema: "legal",
                table: "user_profiles",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_profiles_Status",
                schema: "legal",
                table: "user_profiles",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "case_documents",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "case_legal_areas",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "case_relations",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "lawyer_licence_applications",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "cases",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "user_profiles",
                schema: "legal");
        }
    }
}
