namespace MovieTicketBookingSystem;

class Program
{
    static void Main(string[] args)
    {
        Cinema cinema = new Cinema("EKHNATOON");
        Console.WriteLine("=== Cinema Opened ===");
        cinema.OpenCinema();
        Console.WriteLine(
            "// Ticket t = new Ticket(\"Test\", 100);  // ERROR: Cannot create instance of abstract type 'Ticket'");

        Console.WriteLine("\n--- All Tickets (from Cinema.Reporting)");
        var standard = new StandardTicket("A5", "Inception", 80);
        standard.Book();
        cinema.AddTicket(standard);
        var vip = new VIPTicket(true, 50, "Avengers", 200);
        vip.Book();
        cinema.AddTicket(vip);
        var imax = new IMAXTicket(true, "Dune", 130);
        imax.Book();
        cinema.AddTicket(imax);
        cinema.PrintAllTickets();

        Console.WriteLine("\n--- Polymorphism: final Price per Ticket ---");
        foreach (var ticket in cinema._tickets)
            if (ticket != null)
                Console.WriteLine($"{ticket.GetType().Name} => Final Price: {ticket.CalculatedPrice():F2}");

        Console.WriteLine("\n--- Extension Method: Receipt ---");
        Console.WriteLine(vip.Receipt());

        Console.WriteLine("\n--- Extension Method: Total Revenue ---");
        Console.WriteLine($"Total Revenue: {cinema._tickets.TotalRevnue()}");

        Console.WriteLine("\n=== Cinema Closed ===");
        cinema.CloseCinema();
    }
}