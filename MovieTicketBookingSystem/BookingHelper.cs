namespace MovieTicketBookingSystem;

static class BookingHelper
{
    private static double _counter;

    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
    {
        double total = numberOfTickets * pricePerTicket;
        if (numberOfTickets >= 5) total *= .9;
        return total;
    }

    public static string GenerateBookingReference() => $"BK-{++_counter}";

    public static void Print(IPrint[] item)
    {
        foreach (var i in item)
            Console.WriteLine(i.PrintInfo());
    }
}