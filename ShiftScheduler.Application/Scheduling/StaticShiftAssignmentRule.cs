using ShiftScheduler.Domain.Entities;

namespace ShiftScheduler.Application.Scheduling;

public class StaticShiftAssignmentRule
{
    public Shift Shift { get; set; } = default!;
    public IEnumerable<DayOfWeek> DaysOfWeek { get; set; } = new List<DayOfWeek>();
}