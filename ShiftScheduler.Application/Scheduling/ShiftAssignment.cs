using ShiftScheduler.Domain.Entities;

namespace ShiftScheduler.Application.Scheduling;

public class ShiftAssignment
{
    public Guid OperatorId { get; set; }
    public string OperatorName { get; set; }
    
    public DateTime Date { get; set; }
    public Shift AssignedShift { get; set; }

    public override string ToString() =>
        $"{Date: ddd dd MMM}: {OperatorName} → {AssignedShift.GetType().Name}";
}