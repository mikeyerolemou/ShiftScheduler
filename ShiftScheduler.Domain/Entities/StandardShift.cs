namespace ShiftScheduler.Domain.Entities;

public class StandardShift : Shift
{
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
    
    public override TimeSpan TotalDuration() => End - Start;

    public override TimeSpan StartTime() => Start;

    public override TimeSpan EndTime() => End;
    
    public override string ToString() =>
        $@"{Name} ({Start:hh\:mm} - {End:hh\:mm})";
}