using ShiftScheduler.Domain.Entities;

namespace ShiftScheduler.Application.Interfaces;

public interface ISchedulerService
{
    ScheduleResult GenerateSchedule(DateOnly startDate, DateOnly endDate);
}