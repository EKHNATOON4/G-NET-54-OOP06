namespace MovieTicketBookingSystem;

public partial class Cinema
{
    public void AddTicket(Ticket t) => _tickets.Add(t);
    public void PrintAllTickets()
    {
        for (int i = 0; i < _tickets.Count; i++)
        {
            Console.WriteLine(_tickets[i].PrintInfo());
        }
    }

    public void OpenCinema() => _projector.Start();
    
    public void CloseCinema() => _projector.Stop();

    public static void ProcessCinema(Ticket ticket) => Console.WriteLine(ticket.PrintInfo());   
}