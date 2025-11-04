namespace Exception.Models;

public class Metting
{
    public string Fullname { get; set; }
    public DateTime Fromdate { get; set; }
    public DateTime ToDate { get; set; }

    public Metting(string fullname, DateTime fromdate, DateTime todate)
    {
        Fullname= fullname;
        Fromdate= fromdate;
        ToDate= todate;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Fullname:{Fullname}\nFromDate:{Fromdate}\nToDate:{ToDate}");
    }

    
}
