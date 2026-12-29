using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianLegal.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LegalLibrary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "legal_sources",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Jurisdiction = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SourceType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IssuingBody = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LanguageCode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Summary = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    PublicationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EffectiveDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IndexStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    VerifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    VerifiedByProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PublishedByProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    WithdrawnAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RepealedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IndexedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IndexNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_sources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_sources_user_profiles_PublishedByProfileId",
                        column: x => x.PublishedByProfileId,
                        principalSchema: "legal",
                        principalTable: "user_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_legal_sources_user_profiles_VerifiedByProfileId",
                        column: x => x.VerifiedByProfileId,
                        principalSchema: "legal",
                        principalTable: "user_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "legal_source_versions",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    ChangeNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_source_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_source_versions_legal_sources_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "legal",
                        principalTable: "legal_sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "legal_articles",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArticleNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Heading = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Content = table.Column<string>(type: "text", nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_articles_legal_source_versions_VersionId",
                        column: x => x.VersionId,
                        principalSchema: "legal",
                        principalTable: "legal_source_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_legal_articles_VersionId_ArticleNumber",
                schema: "legal",
                table: "legal_articles",
                columns: new[] { "VersionId", "ArticleNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_legal_articles_VersionId_Sequence",
                schema: "legal",
                table: "legal_articles",
                columns: new[] { "VersionId", "Sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_legal_source_versions_SourceId_VersionNumber",
                schema: "legal",
                table: "legal_source_versions",
                columns: new[] { "SourceId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_legal_sources_IndexStatus",
                schema: "legal",
                table: "legal_sources",
                column: "IndexStatus");

            migrationBuilder.CreateIndex(
                name: "IX_legal_sources_Jurisdiction_SourceType_ReferenceNumber",
                schema: "legal",
                table: "legal_sources",
                columns: new[] { "Jurisdiction", "SourceType", "ReferenceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_legal_sources_PublishedByProfileId",
                schema: "legal",
                table: "legal_sources",
                column: "PublishedByProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_sources_Status_Jurisdiction",
                schema: "legal",
                table: "legal_sources",
                columns: new[] { "Status", "Jurisdiction" });

            migrationBuilder.CreateIndex(
                name: "IX_legal_sources_VerifiedByProfileId",
                schema: "legal",
                table: "legal_sources",
                column: "VerifiedByProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "legal_articles",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "legal_source_versions",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "legal_sources",
                schema: "legal");
        }
    }
}
