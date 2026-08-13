using System;

#region Question 1 - DeliveryAddress

struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return BuildingNumber + " " + Street + ", " + City;
    }
}

#endregion


#region Question 2 and 3 and 4 - Shipment

class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;


    // TrackingCode
    public string TrackingCode
    {
        get
        {
            return trackingCode;
        }

        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }
        }
    }


    // Description
    public string Description
    {
        get
        {
            return description;
        }

        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }


    // Weight
    public decimal Weight
    {
        get
        {
            return weight;
        }

        set
        {
            if (value > 0)
            {
                weight = value;
            }
        }
    }


    // DeliveryFee
    public decimal DeliveryFee
    {
        get
        {
            return deliveryFee;
        }

        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }


    // Destination
    public DeliveryAddress Destination
    {
        get;
        set;
    }


    // EstimatedCost
    public decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }


    #region Question 3 - Constructors

    // First Constructor
    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;

        Destination = new DeliveryAddress(
            "Unknown",
            "Unknown",
            0
        );
    }


    // Second Constructor
    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        TrackingCode = trackingCode;

        if (string.IsNullOrWhiteSpace(description))
        {
            Description = "Unknown";
        }
        else
        {
            Description = description;
        }


        if (weight > 0)
        {
            Weight = weight;
        }
        else
        {
            Weight = 1;
        }


        if (deliveryFee > 0)
        {
            DeliveryFee = deliveryFee;
        }
        else
        {
            DeliveryFee = 50;
        }


        Destination = destination;
    }

    #endregion


    #region Question 4 - Methods

    // Update Delivery Fee
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }


    // Print Shipment
    public void PrintShipment()
    {
        Console.WriteLine("TrackingCode: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight + " KG");
        Console.WriteLine("DeliveryFee: " + DeliveryFee + " EGP");
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }

    #endregion
}

#endregion


#region Question 5 - DeliveryCenter

class DeliveryCenter
{
    private Shipment[] shipments = new Shipment[10];


    // Integer Indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < 10)
            {
                return shipments[index];
            }

            return null;
        }

        set
        {
            if (index >= 0 && index < 10)
            {
                shipments[index] = value;
            }
        }
    }


    // String Indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < 10; i++)
            {
                if (shipments[i] != null)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
            }

            return null;
        }
    }


    // Add Shipment
    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < 10; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

#endregion


#region Question 6 - Main

class Program
{
    static void Main()
    {
        // Create Delivery Center
        DeliveryCenter center = new DeliveryCenter();


        #region Question 6 - Enter Three Shipments

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine();
            Console.WriteLine("Enter Shipment " + (i + 1) + " Data");


            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();


            Console.Write("Description: ");
            string description = Console.ReadLine();


            Console.Write("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine());


            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine());


            Console.Write("City: ");
            string city = Console.ReadLine();


            Console.Write("Street: ");
            string street = Console.ReadLine();


            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());


            DeliveryAddress address =
                new DeliveryAddress(
                    city,
                    street,
                    buildingNumber
                );


            Shipment shipment =
                new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );


            bool added = center.AddShipment(shipment);


            if (added)
            {
                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is full.");
            }
        }

        #endregion


        #region Question 6 - Print Three Shipments

        Console.WriteLine();
        Console.WriteLine("--- All Shipments ---");


        for (int i = 0; i < 3; i++)
        {
            Shipment shipment = center[i];


            if (shipment != null)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }
        }

        #endregion


        #region Question 6 - Search Shipment

        Console.Write("Enter a tracking code to search: ");
        string code = Console.ReadLine();


        Shipment result = center[code];


        if (result != null)
        {
            Console.WriteLine(
                "Shipment found: " +
                result.TrackingCode +
                " - " +
                result.Description
            );
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        #endregion


        #region Question 1 - Struct Copy Test

        Console.WriteLine();
        Console.WriteLine("--- Struct Copy Test ---");


        DeliveryAddress originalAddress =
            new DeliveryAddress(
                "Cairo",
                "Tahrir Street",
                15
            );


        // Copy originalAddress
        DeliveryAddress copiedAddress = originalAddress;


        // Modify the copy
        copiedAddress.BuildingNumber = 20;
        copiedAddress.Street = "Makram Ebeid Street";


        // Print original
        Console.WriteLine(
            "Original Address: " +
            originalAddress.GetFullAddress()
        );


        // Print copy
        Console.WriteLine(
            "Copied Address: " +
            copiedAddress.GetFullAddress()
        );

        #endregion
    }
}

#endregion