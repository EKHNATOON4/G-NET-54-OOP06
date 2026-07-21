namespace MovieTicketBookingSystem;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; }
    public decimal ServiceFee { get; }= 50;

    public VIPTicket(bool loungeAccess, decimal serviceFee, string moviesName, decimal price) : base(moviesName, price)
    {
        LoungeAccess = loungeAccess;
        ServiceFee = serviceFee;
    }

    public string PrintTicket() =>
        $"{base.PrintInfo()} | Lounge Access: {LoungeAccess} | Service Fee: {ServiceFee} EGP";
    
    public object Clone() => new VIPTicket(LoungeAccess, ServiceFee, MoviesName, Price);

    public override decimal CalculatedPrice() => Price * 1.20m;
}