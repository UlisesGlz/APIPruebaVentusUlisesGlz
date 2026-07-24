using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PruebaVentusUlisesGlz.Migrations
{
    public partial class AddTaskStatusAndPriorityCatalogs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskPriorities",
                columns: table => new
                {
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskPriorities", x => x.PriorityId);
                });

            migrationBuilder.CreateTable(
                name: "TaskStatus",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskStatus", x => x.StatusId);
                });

            migrationBuilder.InsertData(
                table: "TaskPriorities",
                columns: new[] { "PriorityId", "Name" },
                values: new object[,]
                {
                    { 1, "Baja" },
                    { 2, "Media" },
                    { 3, "Alta" }
                });

            migrationBuilder.InsertData(
                table: "TaskStatus",
                columns: new[] { "StatusId", "Name" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "En Proceso" },
                    { 3, "Completada" }
                });

            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Tasks_AuditStatusChange;");
            migrationBuilder.Sql("UPDATE Tasks SET PriorityId = PriorityId + 1, StatusId = StatusId + 1;");
            migrationBuilder.Sql("UPDATE TaskAudits SET PriorityId = PriorityId + 1 WHERE PriorityId IS NOT NULL;");
            migrationBuilder.Sql("UPDATE TaskAudits SET StatusId = StatusId + 1 WHERE StatusId IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_PriorityId",
                table: "Tasks",
                column: "PriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_StatusId",
                table: "Tasks",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_TaskPriorities_PriorityId",
                table: "Tasks",
                column: "PriorityId",
                principalTable: "TaskPriorities",
                principalColumn: "PriorityId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_TaskStatus_StatusId",
                table: "Tasks",
                column: "StatusId",
                principalTable: "TaskStatus",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Tasks_Audit;");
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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Limpiamos el trigger actual
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Tasks_AuditStatusChange;");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_TaskPriorities_PriorityId",
                table: "Tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_TaskStatus_StatusId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_StatusId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_PriorityId",
                table: "Tasks");

            migrationBuilder.Sql("UPDATE Tasks SET PriorityId = PriorityId - 1, StatusId = StatusId - 1 WHERE PriorityId > 0 AND StatusId > 0;");
            migrationBuilder.Sql("UPDATE TaskAudits SET PriorityId = PriorityId - 1 WHERE PriorityId IS NOT NULL AND PriorityId > 0;");
            migrationBuilder.Sql("UPDATE TaskAudits SET StatusId = StatusId - 1 WHERE StatusId IS NOT NULL AND StatusId > 0;");

            migrationBuilder.DropTable(
                name: "TaskPriorities");

            migrationBuilder.DropTable(
                name: "TaskStatus");

            // CORREGIDO: Restauramos el trigger original TR_Tasks_Audit que existía antes de esta migración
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
    }
}