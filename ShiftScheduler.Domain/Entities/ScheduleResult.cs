namespace ShiftScheduler.Domain.Entities;

public class ScheduleResult
{
    public Dictionary<DateOnly, List<(Shift Shift, Employee Operator)>> DailyAssignments  { get; set; } = new();
}