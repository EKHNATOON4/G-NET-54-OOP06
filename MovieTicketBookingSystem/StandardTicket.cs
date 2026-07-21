namespace MovieTicketBookingSystem;

class StandardTicket : Ticket
{
    public string SeatNumber { get; }
    
    public StandardTicket(string seatNumber, string moviesName, decimal price) : base(moviesName, price)
    {
        SeatNumber = seatNumber;
    }

    public string PrintTicket() => $"{base.PrintInfo()} | SeatNumber: {SeatNumber}";

    public object Clone() => new StandardTicket(SeatNumber, MoviesName, Price);

    public override decimal CalculatedPrice() => Price * 1.14m;
}