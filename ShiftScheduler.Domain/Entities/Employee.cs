namespace ShiftScheduler.Domain.Entities;

public class Employee
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public List<DayOfWeek> AvailableDays { get; set; } = new();
    public int MaxHoursPerWeek { get; set; }
}