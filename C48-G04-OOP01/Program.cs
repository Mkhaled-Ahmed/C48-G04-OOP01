namespace C48_G04_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question1
            #region Question 1-a
            //1: a) What happens when a DeliveryAddress variable is copied into another variable
            //      and the copy is modified?

            // When a DeliveryAddress variable is copied into another variable,
            // a separate copy of the value is created.
            // Modifying the copied variable does not affect the original variable. 
            #endregion

            #region Question 1-b
            //1: b) What happens when a Customer variable is copied into another variable
            //      and one variable modifies the object

            // When a Customer variable is copied into another variable,
            // both variables reference the same object.
            // Modifying the object through one variable affects the other.

            #endregion
            #endregion
            #region Question2
            //a) Identify at least three problems with this design from an encapsulation perspective.

            // 1. The fields are public, so they can be accessed and modified directly from outside the struct.
            // 2. There is no validation, so invalid values can be assigned.
            // 3. There is no control over read/write access to the data.

            //b) How can private fields and public properties improve this design?

            // Private fields prevent direct access from outside the struct.
            // Public properties provide controlled access to the fields.
            // Properties can control reading and writing and can apply validation before assigning values.
            #endregion
            #endregion

            #region Part02
            DeliveryAddress deliveryAddress1 = new DeliveryAddress("New Cairo", "11 Street", 123);


            DeliveryAddress deliveryAddress2 = deliveryAddress1;  // Copying the value of deliveryAddress_1 into deliveryAddress_2

            deliveryAddress2.City = "Dokki";
            deliveryAddress2.Street = "10 Street";
            deliveryAddress2.BuildingNumber = 456;


            Console.WriteLine($"Delivery Address 1: {deliveryAddress1.GetFullAddress()}");

            Console.WriteLine($"Delivery Address 2: {deliveryAddress2.GetFullAddress()}");
            #endregion

            #region part03

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            #region Read And Add Shipments

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"--- Enter Shipment {i + 1} Data ---");

                string trackingCode =
                    ReadRequiredText("Tracking Code: ");

                string description =
                    ReadRequiredText("Description: ");

                double weight =
                    ReadPositiveDouble("Weight: ");

                decimal deliveryFee =
                    ReadPositiveDecimal("Delivery Fee: ");

                string city =
                    ReadRequiredText("City: ");

                string street =
                    ReadRequiredText("Street: ");

                int buildingNumber =
                    ReadInteger("Building Number: ");

                DeliveryAddress destination = new DeliveryAddress(
                    city,
                    street,
                    buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    destination);

                bool isAdded = deliveryCenter.AddShipment(shipment);

                if (isAdded)
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Shipment could not be added.");

                Console.WriteLine();
            }

            #endregion

            #region Print Using Integer Indexer

            Console.WriteLine("--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                Shipment shipment = deliveryCenter[i];

                if (!string.IsNullOrWhiteSpace(shipment.TrackingCode))
                {
                    Console.WriteLine($"--- Shipment {i + 1} ---");
                    shipment.PrintShipment();
                    Console.WriteLine();
                }
            }

            #endregion

            #region Search Using String Indexer

            string searchTrackingCode =
                ReadRequiredText("Enter a tracking code to search: ");

            Shipment searchResult =
                deliveryCenter[searchTrackingCode];

            if (string.IsNullOrWhiteSpace(searchResult.TrackingCode))
            {
                Console.WriteLine("Shipment not found.");
            }
            else
            {
                Console.WriteLine("Shipment found:");
                searchResult.PrintShipment();
            }

            #endregion

            #region Input Helper Methods

            static string ReadRequiredText(string message)
            {
                while (true)
                {
                    Console.Write(message);

                    string input =
                        Console.ReadLine() ?? string.Empty;

                    if (!string.IsNullOrWhiteSpace(input))
                        return input;

                    Console.WriteLine(
                        "Value cannot be empty. Please try again.");
                }
            }

            static double ReadPositiveDouble(string message)
            {
                while (true)
                {
                    Console.Write(message);

                    bool isValid = double.TryParse(
                        Console.ReadLine(),
                        out double value);

                    if (isValid && value > 0)
                        return value;

                    Console.WriteLine(
                        "Enter a number greater than 0.");
                }
            }

            static decimal ReadPositiveDecimal(string message)
            {
                while (true)
                {
                    Console.Write(message);

                    bool isValid = decimal.TryParse(
                        Console.ReadLine(),
                        out decimal value);

                    if (isValid && value > 0)
                        return value;

                    Console.WriteLine(
                        "Enter a number greater than 0.");
                }
            }

            static int ReadInteger(string message)
            {
                while (true)
                {
                    Console.Write(message);

                    bool isValid = int.TryParse(
                        Console.ReadLine(),
                        out int value);

                    if (isValid)
                        return value;

                    Console.WriteLine(
                        "Enter a valid integer number.");
                }
            }

            #endregion

            #endregion


        }
    }
}
