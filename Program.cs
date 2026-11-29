public struct DeliveryAddress
{
    public string City;
    public string Street;
}

public class Customer
{
    public string Name;
}

class Program
{
    static void Main()
    {
        #region Question 1 (a)
        // a.What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

        DeliveryAddress address01 = new DeliveryAddress();
        address01.City = "Cairo";
        DeliveryAddress address02 = address01;
        address02.City  = "Giza";

        Console.WriteLine(address01.City); // Cairo
        Console.WriteLine(address02.City); // Giza
        // It does not affect the original variable because DeliveryAddress is a value type (struct).
        #endregion
    }
}