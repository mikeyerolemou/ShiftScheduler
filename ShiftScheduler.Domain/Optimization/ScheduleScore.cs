namespace ShiftScheduler.Domain.Optimization;

public class ScheduleScore
{
    public int HardScore { get; set; }
    public int SoftScore { get; set; }

    public bool IsFeasible() => HardScore == 0;

    public static ScheduleScore operator +(ScheduleScore a, ScheduleScore b)
    {
        return new ScheduleScore
        {
            HardScore = a.HardScore + b.HardScore,
            SoftScore = a.SoftScore + b.SoftScore
        };
    }
}