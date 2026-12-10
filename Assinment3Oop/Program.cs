using Assinment3Oop.Models;

namespace Assinment3Oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Overloading, Overriding, and Binding
            //a) What is the difference between Method Overloading and Method Overriding?
            /*Method Overloading: Occurs when multiple methods have the same name but different parameters 
               (different number, type, or order of parameters) within the same class. It is resolved at compile-time.
	         * Method Overriding: Occurs when a child class provides a specific implementation for a method that is already defined in its parent class. 
               The method must have the same name, return type, and parameters. It is resolved at runtime.
             */
            //b) What is the difference between Static Binding and Dynamic Binding?
            /*Static Binding (Early Binding): The method call is linked to its implementation at compile-time. 
               It is used with static, private, and non-virtual methods, and with Method Overloading.
	         * Dynamic Binding (Late Binding): The method call is linked to its implementation at runtime based on the actual object type. 
                It is used with virtual methods and Method Overriding.
             */
            #endregion

            #region Q2 Sealed Classes and Methods
            //a) What is the purpose of the sealed keyword when applied to a class?
            // the sealed keyword prevents other classes from inheriting from this class. It stops the inheritance chain.

            //b) What is the difference between a sealed class and a sealed method?
            /*Sealed Class: Prevents the entire class from being inherited (no child classes can be created from it).
              
	         *Sealed Method: Prevents a specific method from being overridden further in any derived class. 
               (Note: A sealed method must be an override of a virtual method from a base class).
             */

            //c) Can a sealed method be overridden? Why?
            /*No, a sealed method cannot be overridden. 
                The whole purpose of the sealed keyword is to explicitly prevent further overriding in derived classes.
             */

            #endregion

            #region Part 2
            // 1. Create Driver & DeliveryCenter
            Driver driver = new Driver { DriverId = 101, FullName = "Ahmed Mohamed", PhoneNumber = "01000000000" };
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;

            // 2. Create Shipments
            DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            StandardShipment std = new StandardShipment("SH001", "Laptop", 3, 80, addr1);

            DeliveryAddress addr2 = new DeliveryAddress("Giza", "Pyramids", 10);
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr2, 30);

            DeliveryAddress addr3 = new DeliveryAddress("Alex", "Corniche", 5);
            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8, 120, addr3, "Germany", 100);

            // 3. Add to center
            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

            // 4. Print All
            center.PrintAllShipments();

            // 5. DeliveryHelper
            Console.WriteLine("\nPrinting Using DeliveryHelper...\n");
            DeliveryHelper.PrintShipmentDetails(std);
            DeliveryHelper.PrintShipmentDetails(exp);
            DeliveryHelper.PrintShipmentDetails(intl);

            // 6. Demonstrate UpdateWeight Overloading
            Console.WriteLine("\nUpdating Weight...\n");
            Console.WriteLine($"Original Weight : {std.Weight} KG");

            std.UpdateWeight(5); // Overload 1
            Console.WriteLine($"Updated Weight : {std.Weight} KG");

            std.UpdateWeight(5, 0.5m); // Overload 2
            Console.WriteLine($"Updated Weight After Packing : {std.Weight} KG");
            Console.WriteLine(new string('=', 60));

            // 7. Array of mixed Shipment types
            Console.WriteLine("\nPrinting Using Shipment[]...\n");
            Shipment[] mixedShipments = { std, exp, intl };
            foreach (var s in mixedShipments)
            {
                if (s is StandardShipment) Console.WriteLine("Standard Shipment...");
                else if (s is ExpressShipment) Console.WriteLine("Express Shipment...");
                else if (s is InternationalShipment) Console.WriteLine("International Shipment...");
            }
            Console.WriteLine(new string('=', 60));

            // 8. Demonstrate Sealed Class & Sealed Method
            Console.WriteLine("\nDemonstrating Sealed concepts...");
            CompletedShipment completed = new CompletedShipment("SH999", "Delivered Item", 1, 50, addr1);
            Console.WriteLine($"Created Sealed Class: {completed.GetType().Name}");

            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH888", "Urgent", 2, 100, addr1, "UK", 150);
            priority.GenerateCustomsReport();

            Console.ReadKey();
        
            #endregion
        }
    }
}
