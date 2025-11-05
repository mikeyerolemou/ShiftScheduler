using ShiftScheduler.Domain.Entities;

namespace ShiftScheduler.Application.Scheduling;

public class ScheduleBuilder
{
    private readonly List<Employee> _operators;
    private readonly List<Shift> _shifts;
    private readonly DateOnly _startDate;
    private readonly DateOnly _endDate;

    private readonly List<ShiftAssignment> _assignments = new();

    public ScheduleBuilder(
        List<Employee> operators,
        List<Shift> shifts,
        DateOnly startDate,
        DateOnly endDate)
    {
        _operators = operators;
        _shifts = shifts;
        _startDate = startDate;
        _endDate = endDate;
    }

    public List<ShiftAssignment> Build()
    {
        AssignStaticShifts();
        DistributeNormalShifts();
        ApplyOperatorRequests();
        EnsureCoverageConstraints();

        return _assignments;
    }

    private void AssignStaticShifts()
    {
        // TODO: assign shifts that are fixed (non-rotating)
    }

    private void DistributeNormalShifts()
    {
        // TODO: assign rotating normal shifts
    }

    private void ApplyOperatorRequests()
    {
        // TODO: check for and respect operator's single monthly request
    }

    private void EnsureCoverageConstraints()
    {
        // TODO: enforce opening/closing coverage rules (2 at 07:30, 3 at 18:00)
    }
}