using ShiftScheduler.Application.Interfaces;
using ShiftScheduler.Domain.Entities;

namespace ShiftScheduler.Application.Services;

public class SchedulerService : ISchedulerService
{
    private readonly List<Operator> _operators;
    private readonly List<Shift> _shifts;

    public SchedulerService(List<Operator> operators, List<Shift> shifts)
    {
        _operators = operators;
        _shifts = shifts;
    }

    public ScheduleResult GenerateSchedule(DateOnly startDate, DateOnly endDate)
    {
        var result = new ScheduleResult();

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                continue;
        }
        
        return result;
    }
}