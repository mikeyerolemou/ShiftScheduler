using ShiftScheduler.Domain.Enums;

namespace ShiftScheduler.Domain.Entities;

public abstract class Shift
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public ShiftType Type { get; set; }
    public IEnumerable<DayOfWeek> StaticDays { get; set; } = new List<DayOfWeek>();

    public abstract TimeSpan TotalDuration();
    public abstract TimeSpan StartTime();
    public abstract TimeSpan EndTime();
    public abstract override string ToString();
}