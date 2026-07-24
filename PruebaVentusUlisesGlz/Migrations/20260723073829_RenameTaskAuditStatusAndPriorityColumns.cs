using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaVentusUlisesGlz.Migrations
{
    public partial class RenameTaskAuditStatusAndPriorityColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Tasks_AuditStatusChange;");
        }
    }
}
