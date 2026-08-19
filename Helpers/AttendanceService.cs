public class AttendanceService
{
    private readonly HashSet<string> attendingEvents = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> AttendingEvents => attendingEvents;

    public bool IsAttending(string eventTitle) => attendingEvents.Contains(eventTitle);

    public void ToggleAttendance(string eventTitle)
    {
        if (!attendingEvents.Add(eventTitle))
        {
            attendingEvents.Remove(eventTitle);
        }
    }
}