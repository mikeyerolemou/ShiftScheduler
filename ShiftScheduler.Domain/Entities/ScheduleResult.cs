namespace ShiftScheduler.Domain.Entities;

public class ScheduleResult
{
    public Dictionary<DateOnly, List<(Shift Shift, Operator Operator)>> DailyAssignments  { get; set; } = new();
}