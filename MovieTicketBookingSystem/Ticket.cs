namespace MovieTicketBookingSystem;

public enum TicketStatus
{
    Available,
    Booked,
    Canceled
}

public abstract class Ticket : IPrint, IBooking
{
    public string MoviesName { get; set; }
    decimal _price;
    private static int _totalTickets;
    public int TicketId { get; }
    
    public TicketStatus Status { get; private set; } =  TicketStatus.Available;

    public decimal Price
    {
        get => _price;
        set
        {
            if (value > 0) _price = value;
        }
    }

    public abstract decimal CalculatedPrice();
    
    public Ticket(string moviesName, decimal price)
    {
        MoviesName = moviesName;
        Price = price;
        TicketId = ++_totalTickets;
    }

    public static int GetTotalTickets() => _totalTickets;

    public virtual string PrintInfo() =>
        $"[Ticket #{TicketId}] {this.MoviesName} | Price: {Price} EGP | After Tax: {CalculatedPrice():F2} EGP | Status: {Status}";

    public void Book()
    {
        if (Status == TicketStatus.Booked)
        {
            Console.WriteLine("this ticket is booked");
            return;
        }
        Status = TicketStatus.Booked;
    }

    public void Cancel()
    {
        if (Status != TicketStatus.Booked)
        {
            Console.WriteLine("this ticket can't be cancelled");
            return;
        }
        Status = TicketStatus.Canceled;
    }
}