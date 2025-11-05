using ShiftScheduler.Domain.Entities;

namespace ShiftScheduler.Domain.Optimization;

public class ScoreCalculator
{
    public ScheduleScore CalculateScore(Schedule schedule)
    {
        var score = new ScheduleScore();

        score.HardScore -= CountUnassignedShifts(schedule);
        
        return score;
    }

    private int CountUnassignedShifts(Schedule schedule) =>
        schedule.Assignments.Count(a => a.Employee == null);
    
    private int CountAvailabilityViolations(Schedule schedule) =>
        schedule.Assignments
            .Where(a => a.Employee != null)
            .Count(a => !a.Employee.AvailableDays.Contains(a.Date.DayOfWeek));
    
}