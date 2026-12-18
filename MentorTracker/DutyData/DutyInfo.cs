namespace MentorTracker.DutyData;

internal class DutyInfo(string dutyName, bool refilled)
{
    public string DutyName { get; set; } = dutyName;
    public bool Cleared { get; set; }
    public bool Refilled { get; } = refilled;

    public DutyInfo(string dutyName, bool refilled, bool cleared) : this(dutyName, refilled)
    {
        Cleared = cleared;
    }
    public void MarkCleared()
    {
        Cleared = true;
    }
    
}