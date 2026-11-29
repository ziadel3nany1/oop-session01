using System.Security.Cryptography.X509Certificates;

public struct DeliveryAddress
{
    private string City;
    private string Street;
    private int BuildingNumber; 
    public DeliveryAddress(string city, string street, int bnumber)
    {
        City = city;
        Street = street;
        BuildingNumber = bnumber;
    }
    public string GetfullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

public class Customer
{
    public string Name;
}

public struct Shipment
{
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;
    public DeliveryAddress Destination { get; set; }
    public string TrackingCode 
    {
        get { return trackingCode; }
        
    }
    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }
    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }
    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }
    public decimal EstimatedCost
    {
        get
        {
            return deliveryFee + ((decimal)weight*5);
        }
    }
    public Shipment(string tcode)      
    {
        if(string.IsNullOrWhiteSpace(trackingCode))
            this.trackingCode = tcode;
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        this.Destination = new DeliveryAddress("Unknown","Unknown",0);
    }
    public Shipment(string tcode ,string descrip , double w , decimal dfee,DeliveryAddress dest)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            this.trackingCode = tcode;
        if (string.IsNullOrWhiteSpace(descrip))
            this.description = descrip;
        if (w > 0)
            this.weight = w;
        if (dfee > 0)
            this.deliveryFee = dfee;
        if (dest.GetfullAddress() != null)
            this.Destination = dest;
    }
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            this.deliveryFee = newFee;
        }
    }
    public void PrintShipmentDetails()
    {
        Console.WriteLine($"Tracking Code: {trackingCode}");
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"Weight: {weight} kg");
        Console.WriteLine($"Delivery Fee: {deliveryFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        Console.WriteLine($"Destination: {Destination.GetfullAddress()}");
    }
}
public struct DelivaryCenter
{
    private Shipment[] shipments;
    public DelivaryCenter(int size)
    {
        shipments = new Shipment[size];
    }
    public Shipment this[int index]
    {
        get
        {
            if (index >=0 && index <shipments.Length)
                return shipments[index];
            return default(Shipment);
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }
        }
    }
    public Shipment this[string tcode]
    {
        get
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == tcode)
                    return shipments[i];
            }
            return default(Shipment);
        }

    }
    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i].TrackingCode == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

}
class Program
{
    public static void ReadShipments(int num , DelivaryCenter center)
    {

        string trackingCode, description, city, street;
        double w;
        decimal dfee;
        int bnumber;
        bool isValid = true;

        for (int i = 0; i < num; i++)
        {
            
                Console.WriteLine($"Enter Shipment {i+1} Data");
            do
            {
                Console.Write("Tracking Code: ");
                trackingCode = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(trackingCode));
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(description));
            do
            {
                Console.Write("Weight: ");
                isValid = double.TryParse(Console.ReadLine(),out w);
            } while (w <= 0 && !isValid);
            do
            {
                Console.Write("Delivery Fee: ");
                isValid = decimal.TryParse(Console.ReadLine(), out dfee);
            } while (dfee <= 0 && !isValid);
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(city));
            do
            {
                Console.Write("Street: ");
                street = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(street));
            do
            {
                Console.Write("Building Number: ");
                isValid = int.TryParse(Console.ReadLine(), out bnumber);
            } while (bnumber <= 0 && !isValid);

            DeliveryAddress dest = new DeliveryAddress(city, street, bnumber);
            Shipment shipment = new Shipment(trackingCode, description, w, dfee, dest);
            center.AddShipment(shipment);
            if (center.AddShipment(shipment) == false)
            {
                Console.WriteLine("Failed to add shipment. The delivery center is full.");
            }
            else
            {
                Console.WriteLine($"Shipment {i+1} added successfully.");
            }
            Console.Clear();
        }
    }
    static void Main()
    {
        #region Question 1 (a)
        // a.What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

        //DeliveryAddress address01 = new DeliveryAddress();
        //address01.City = "Cairo";
        //DeliveryAddress address02 = address01;
        //address02.City  = "Giza";

        //Console.WriteLine(address01.City); // Cairo
        //Console.WriteLine(address02.City); // Giza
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

        #region Smart Delivery Management System
        Console.Clear();
        DelivaryCenter center = new DelivaryCenter(10);
        ReadShipments(1,center);
        
        Console.WriteLine("Enter a tracking code to search for a shipment:");
        string searchCode = Console.ReadLine();

        Shipment found = center[searchCode];

        if (found.TrackingCode != null)
        {
            Console.WriteLine("Shipment found:");
            found.PrintShipmentDetails();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }



        #endregion
    }

}