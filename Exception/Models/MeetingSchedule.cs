using Exception.Exception;

namespace Exception.Models;

public class MeetingSchedule
{
    Metting[] Meetings;
    private static int count = 0;

    public MeetingSchedule()
    {
        Meetings = new Metting[10];

    }



    public void SetMeeting(string fullname, DateTime fromdate, DateTime todate)
    {
        foreach (var meet in Meetings)
        {

            if ((meet?.Fromdate >= fromdate && meet?.ToDate <= todate) || 
                (meet?.Fromdate <= fromdate && meet?.ToDate >= fromdate) ||
                (meet?.Fromdate <= todate && todate <= meet?.ToDate))
            {
                throw new ReservedDateIntervalException("There is a meeting on this date.");
            }
        }
        if (fromdate > todate)
        {
            throw new WrongDateIntervalExceptiob("Fromdate cannot be greater than Todate");
        }
        Meetings[count++] = new Metting(fullname, fromdate, todate);
    }

    public void ShowAllInfo()
    {
        foreach(var meet in Meetings)
        {
            if(meet != null)
            {
                meet.ShowInfo();
            }
        }
    }
}
