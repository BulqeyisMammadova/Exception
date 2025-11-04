using Exception.Exception;
using Exception.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

MeetingSchedule meetingSchedule = new();

try
{
    //meetingSchedule.SetMeeting("A", new DateTime(2025, 8, 10), new DateTime(2025, 7, 15));
    meetingSchedule.SetMeeting("B", new DateTime(2025, 7, 10), new DateTime(2025, 7, 15));
    meetingSchedule.SetMeeting("C",new DateTime(2025, 7, 16), new DateTime(2025, 7, 18));


}
catch (ReservedDateIntervalException ex)
{
    Console.WriteLine(ex.Message);
}
catch (WrongDateIntervalExceptiob ex)
{
    Console.WriteLine(ex.Message);
}
meetingSchedule.ShowAllInfo();
