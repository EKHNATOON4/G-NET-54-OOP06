namespace MovieTicketBookingSystem;

class Projector
{
    public bool IsRunning { get; private set; }

    public void Start()
    {
        IsRunning = true;
        Console.WriteLine("EKHNATOON");
    }

    public void Stop()
    {
        IsRunning = false;
        Console.WriteLine("Projector stopped");
    }
}

public partial class Cinema
{
    public string CinemaName { get; }
    private Projector _projector = new Projector();
    public List<Ticket> _tickets = new();

    public Cinema(string cinemaName)
    {
        CinemaName = cinemaName;
    }
}