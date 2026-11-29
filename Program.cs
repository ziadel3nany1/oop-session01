public struct DeliveryAddress
{
    public string City;
    public string Street;
}

public class Customer
{
    public string Name;
}

public struct Shipment
{
    public string Description;
    public double Weight;
    public decimal DeliveryFee;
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

        #region Question 1 (b)
        // b.What happens when a Customer variable is copied into another variable and one variable modifies the object?

        Customer customer01 = new Customer();
        customer01.Name = "Ziad";
        Customer customer02 = customer01;
        customer02.Name = "Mohamed";

        Console.WriteLine(customer01.Name); // Mohamed
        Console.WriteLine(customer02.Name); // Mohamed
                                            // It affects the original variable because Customer is a reference type (class).

        #endregion

        #region Question 2 (a)
        // a.Identify at least three problems with this design from an encapsulation perspective.

        //1.All fields are public, so they can be accessed and modified directly from outside the struct.
        //2.There is no validation to handle invalid values like negative in weight.
        //3.The data is not protected because any code can modify the fields.

        #endregion

        #region Question 2 (b)
        // b. How can private fields and public properties improve this design?

        // 1.Make fields private to protect the data
        // 2.Using public properties to control access and add validation inside the property setters

        #endregion
    }
}