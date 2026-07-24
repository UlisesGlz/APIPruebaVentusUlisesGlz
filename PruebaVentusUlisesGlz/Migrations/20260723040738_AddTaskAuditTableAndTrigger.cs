using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaVentusUlisesGlz.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskAuditTableAndTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                            name: "TaskAudits",
                            columns: table => new
                            {
                                Id = table.Column<int>(type: "int", nullable: false)
                                    .Annotation("SqlServer:Identity", "1, 1"),
                                TaskId = table.Column<int>(type: "int", nullable: false),
                                Action = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                                PriorityId = table.Column<int>(type: "int", nullable: true),
                                StatusId = table.Column<int>(type: "int", nullable: true),
                                AssignedUser = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                                ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                                ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                            },
                            constraints: table =>
                            {
                                table.PrimaryKey("PK_TaskAudits", x => x.Id);
                            });

            migrationBuilder.Sql(@"
                CREATE OR ALTER TRIGGER TR_Tasks_AuditStatusChange
                ON Tasks
                AFTER UPDATE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    IF UPDATE(StatusId)
                    BEGIN
                        INSERT INTO TaskAudits (TaskId, Action, Title, PriorityId, StatusId, AssignedUser, ModifiedDate)
                        SELECT 
                            i.Id,
                            'STATUS_CHANGE',
                            i.Title,
                            i.PriorityId,
                            i.StatusId,
                            i.AssignedUser,
                            GETUTCDATE()
                        FROM inserted i
                        INNER JOIN deleted d ON i.Id = d.Id
                        WHERE i.StatusId <> d.StatusId;
                    END
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Tasks_Audit;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS TaskAudits;");
        }
    }
}
