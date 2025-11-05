namespace ShiftScheduler.Domain.Entities;

public class ShiftAssignment
{
    public Guid Id { get; set; }
    public Shift Shift { get; set; }
    public Employee Employee { get; set; }
    public DateOnly Date { get; set; }
}