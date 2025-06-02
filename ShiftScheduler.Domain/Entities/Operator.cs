namespace ShiftScheduler.Domain.Entities;

public class Operator
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Email { get; set; }
    public bool HasStaticAssignment { get; set; }
    public IEnumerable<Shift> AssignedShifts  { get; set; } = new List<Shift>();
}