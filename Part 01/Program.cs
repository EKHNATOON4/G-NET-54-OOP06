namespace Part_01;

class Program
{
    static void Main(string[] args)
    {
        #region Q1

        Console.WriteLine("\t\tQUESTION 1");

        Console.WriteLine("- It's simplify the class or method by hiding the complex implementation");
        Console.WriteLine("- Abstraction main focus is what object does and hides implementation complexity," +
                          " but encapsulation main focus is how data is protected and hides the internal state or data");
        string s = """
                   public abstract class PaymentMethod
                   {
                        public abstract void Pay(decimal amount);
                   }
                   
                   public class CreditCard : PaymentMethod
                   {
                        private string _cardNumber;
                        public override void Pay(decimal amount)
                            => cw($"Paid {amount} with  card number {_cardNumber}");
                   }
                   """;
        Console.WriteLine($"- {s}\n abstraction --> abstract class" +
                          $"\n encapsulation --> private field");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q2

        Console.WriteLine("\t\tQUESTION 2");

        Console.WriteLine("- Abstract class defines identity & shared behavior, \n" +
                          "Interface defines roles & capabilities");
        Console.WriteLine("- Multiple inheritance --> interface" +
                          "\nShared implementation --> abstract class" +
                          "\nRepresents is-a hierarchy --> abstract class" +
                          "\nLoosing coupling --> interface");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q3

        Console.WriteLine("\t\tQUESTION 3");

        Console.WriteLine("a) No, because i can't make an instance from abstract class");
        Console.WriteLine("b) - PowerConsumption() --> abstract method(method without ant implementation, suitable for child method have not same behavior of parent\n" +
                          "- Status() --> virtual method(method has the ability to make override on it), suitable for child method may have same behavior or can make another behavior of parent\n" +
                          "- Label() --> concrete method(normal method), suitable for child method have the same behavior of parent");
        Console.WriteLine("c) It returns Standby, because Toaster(child) take the method from Appliance(parent) without any override on it");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q4

        Console.WriteLine("\t\tQUESTION 4");

        Console.WriteLine("a) Partial class allows you to split a single class definition across multiple files, to organization, enable code generation, protect manual code and for team collaboration");
        Console.WriteLine("b) Partial method is declared in one part of a partial class and optionally implemented in another part, the compiler will remove the call entirely");
        Console.WriteLine("c) Extension method lets you add new methods to an existing type without modifying its source code, must be in static class, static method and use this with the first parameter");
        Console.WriteLine("d) the output is:\n" +
                          "Log: result = 20\n20.00");
        
        Console.WriteLine(new string('-', 70));

        #endregion
    }
}
