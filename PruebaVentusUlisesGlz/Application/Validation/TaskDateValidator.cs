using PruebaVentusUlisesGlz.Application.Exceptions;
using TaskStatus = PruebaVentusUlisesGlz.Domain.Enums.TaskStatus;

namespace PruebaVentusUlisesGlz.Application.Validation;

public static class TaskDateValidator
{
    public static void ValidateCreateDates(DateTime createdAt, DateTime? startDate, DateTime? endDate, DateTime? dueDate, TaskStatus status)
    {
        ValidateStartDateAfterCreatedAt(createdAt, startDate);
        ValidateDueDateAfterCreatedAt(createdAt, dueDate);
        ValidateDueDateAfterStartDate(startDate, dueDate);
        ValidateEndDateAfterCreatedAt(createdAt, endDate);
        ValidateEndDateAfterStartDate(startDate, endDate);
        ValidateEndDateRequiredWhenCompleted(endDate, status);
        ValidateEndDateAbsentWhenNotCompleted(endDate, status);
    }
    public static void ValidateUpdateDates(DateTime createdAt, DateTime? startDate, DateTime? endDate, DateTime? dueDate, TaskStatus status)
    {
        ValidateStartDateAfterCreatedAt(createdAt, startDate);
        ValidateDueDateAfterCreatedAt(createdAt, dueDate);
        ValidateDueDateAfterStartDate(startDate, dueDate);
        ValidateEndDateAfterCreatedAt(createdAt, endDate);
        ValidateEndDateAfterStartDate(startDate, endDate);
        ValidateEndDateRequiredWhenCompleted(endDate, status);
        ValidateEndDateAbsentWhenNotCompleted(endDate, status);
    }
    private static void ValidateStartDateAfterCreatedAt(DateTime createdAt, DateTime? startDate)
    {
        if (!startDate.HasValue)
            return;
        if (startDate.Value < createdAt)
            throw new TaskValidationException("La fecha de inicio debe ser mayor o igual a la fecha de creación.");
    }
    private static void ValidateDueDateAfterCreatedAt(DateTime createdAt, DateTime? dueDate)
    {
        if (!dueDate.HasValue)
            return;
        if (dueDate.Value < createdAt)
            throw new TaskValidationException("La fecha límite debe ser mayor o igual a la fecha de creación.");
    }
    private static void ValidateDueDateAfterStartDate(DateTime? startDate, DateTime? dueDate)
    {
        if (!startDate.HasValue)
            return;
        if (!dueDate.HasValue)
            return;
        if (dueDate.Value < startDate.Value)
            throw new TaskValidationException("La fecha límite debe ser mayor o igual a la fecha de inicio.");
    }
    private static void ValidateEndDateAfterCreatedAt(DateTime createdAt, DateTime? endDate)
    {
        if (!endDate.HasValue)
            return;
        if (endDate.Value < createdAt)
            throw new TaskValidationException("La fecha final debe ser mayor o igual a la fecha de creación.");
    }
    private static void ValidateEndDateAfterStartDate(DateTime? startDate, DateTime? endDate)
    {
        if (!startDate.HasValue)
            return;
        if (!endDate.HasValue)
            return;
        if (endDate.Value < startDate.Value)
            throw new TaskValidationException("La fecha final debe ser mayor o igual a la fecha de inicio.");
    }
    private static void ValidateEndDateRequiredWhenCompleted(DateTime? endDate, TaskStatus status)
    {
        if (status != TaskStatus.Completed)
            return;
        if (!endDate.HasValue)
            throw new TaskValidationException("La fecha final es obligatoria cuando el estatus está completado.");
    }
    private static void ValidateEndDateAbsentWhenNotCompleted(DateTime? endDate, TaskStatus status)
    {
        if (status == TaskStatus.Completed)
            return;
        if (!endDate.HasValue)
            return;
        throw new TaskValidationException("La fecha final debe ser nula cuando el estatus no está completado.");
    }
}
