using TaskPriority = PruebaVentusUlisesGlz.Domain.Enums.TaskPriority;
using TaskStatus = PruebaVentusUlisesGlz.Domain.Enums.TaskStatus;

namespace PruebaVentusUlisesGlz.Application.Mapping;

public static class TaskCatalogMapper
{
    public static int ToPriorityId(TaskPriority priority)
    {
        return (int)priority;
    }
    public static TaskPriority ToPriorityEnum(int priorityId)
    {
        return (TaskPriority)(priorityId);
    }
    public static int ToStatusId(TaskStatus status)
    {
        return (int)status;
    }
    public static TaskStatus ToStatusEnum(int statusId)
    {
        return (TaskStatus)(statusId);
    }
}
