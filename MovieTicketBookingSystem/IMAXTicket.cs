namespace MovieTicketBookingSystem;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; }

    public IMAXTicket(bool is3D, string moviesName, decimal price) : base(moviesName, is3D ? price + 30m : price)
    {
        Is3D = is3D;
    }

    public string PrintTicket() => $"{base.PrintInfo()} | Is3D: {Is3D}";

    public object Clone() => new IMAXTicket(Is3D, MoviesName, Price);

    public override decimal CalculatedPrice() => (Price + 50) * 1.14m;
}