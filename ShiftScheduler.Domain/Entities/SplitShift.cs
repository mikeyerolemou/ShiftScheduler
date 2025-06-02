namespace ShiftScheduler.Domain.Entities;

public class SplitShift : Shift
{
    public TimeSpan FirstStart { get; set; }
    public TimeSpan FirstEnd { get; set; }
    public TimeSpan SecondStart { get; set; }
    public TimeSpan SecondEnd { get; set; }
    
    public override TimeSpan TotalDuration() =>
        (FirstEnd - FirstStart) + (SecondEnd - SecondStart);

    public override TimeSpan StartTime() => FirstStart;

    public override TimeSpan EndTime() => SecondEnd;
    
    public override string ToString() =>
        $@"{Name} ({FirstStart:hh\:mm} - {FirstEnd:hh\:mm}, {SecondStart:hh\:mm} - {SecondEnd:hh\:mm})";
}