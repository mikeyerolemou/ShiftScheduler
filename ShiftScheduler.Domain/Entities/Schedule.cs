namespace ShiftScheduler.Domain.Entities;

public class Schedule
{
    public List<ShiftAssignment> Assignments { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();
}