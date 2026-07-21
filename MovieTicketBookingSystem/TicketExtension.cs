namespace MovieTicketBookingSystem;

public static class TicketExtension
{
    public static decimal GetTaxAmount(this Ticket ticket) => ticket.CalculatedPrice() - ticket.Price;

    public static decimal TotalRevnue(this IEnumerable<Ticket> ticket) => ticket.Sum(t => t.CalculatedPrice());

    public static string Receipt(this Ticket ticket) => $"========== RECEIPT ==========\n" +
                                                        $"  Movie    : {ticket.MoviesName}\n" +
                                                        $"  Type     : {ticket.GetType().Name}\n" +
                                                        $"  Price    : {ticket.Price}\n" +
                                                        $"  Final    : {ticket.CalculatedPrice()}\n" +
                                                        $"  Status   : {ticket.Status}\n" +
                                                        $"=============================";
}