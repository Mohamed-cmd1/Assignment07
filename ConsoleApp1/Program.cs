#region Q1
//What is the difference between Method Overloading and Method Overriding? 

// Method Overloading:
// 1. Occurs within the same class.
// 2. Methods have the same name but different parameters (different type or number of parameters).
// 3. Compile-time polymorphism (resolved at compile time).

// Method Overriding:
// 1. Occurs in different classes (base class and derived class).
// 2. Methods have the same name and same parameters.
// 3. Runtime polymorphism (resolved at runtime).


//What is the difference between Static Binding and Dynamic Binding?
// Static Binding: Resolved at compile time. The method to be called is determined by the compiler based on the method signature.
// Dynamic Binding: Resolved at runtime. The method to be called is determined by the runtime based on the object's type.
#endregion

#region Q2 


//What is the purpose of the sealed keyword when applied to a class?
// when you want to restrict the inheritance of a class and ensure that its implementation cannot be modified through subclassing.(class cannot be inherited)

//What is the difference between a sealed class and a sealed method?
//sealed class: A sealed class cannot be inherited by any other class. 
//sealed method: A sealed method is a method that cannot be overridden in derived classes.

//Can a sealed method be overridden? Why?
// No, a sealed method cannot be overridden. The purpose of sealing a method is to prevent further overriding in derived classes, ensuring that the implementation remains unchanged and consistent across the inheritance hierarchy.
#endregion
using Assignment07;
using System.Runtime.CompilerServices;



#region //create Delivery Center
Console.WriteLine( "===============================================");
Console.WriteLine( "Delivery Center");
Console.WriteLine( "===============================================");

Driver driver = new Driver(1, "Ahmed Mohamed ", "012345");  // create driver 
DeliveryCenter center = new DeliveryCenter();
center.Driver = driver;
Console.WriteLine($"Center driver: {center.Driver.FullName}");
Console.WriteLine("-------------------------------------------------");
#endregion


#region // Standard Shipment
Console.WriteLine("\nEnter Standard Shipment Data");

Console.Write("Tracking code: ");
string trackingCode = Console.ReadLine();

Console.Write("Description: ");
string description = Console.ReadLine();

Console.Write("Weight: ");
decimal weight = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city = Console.ReadLine();

Console.Write("Street: ");
string street = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber = int.Parse(Console.ReadLine());

DeliveryAddress destination =
    new DeliveryAddress(city, street, buildingNumber);

StandardShipment standardShipment = new StandardShipment(
    trackingCode, description, weight, deliveryFee, destination);

Console.WriteLine(center.AddShipment(standardShipment)
    ? "Shipment added successfully."
    : "Could not add shipment.");
#endregion

#region//Express Shipment
Console.WriteLine("\nEnter Express Shipment Data");

Console.Write("Tracking code: ");
string trackingCode02 = Console.ReadLine();

Console.Write("Description: ");
string description02 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight02 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee02 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city02 = Console.ReadLine();

Console.Write("Street: ");
string street02 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber02 = int.Parse(Console.ReadLine());

DeliveryAddress destination02 =
    new DeliveryAddress(city02, street02, buildingNumber02);

Console.Write("Extra fee: ");
decimal extraFee02 = decimal.Parse(Console.ReadLine());

ExpressShipment expressShipment = new ExpressShipment(
    trackingCode02,
    description02,
    weight02,
    deliveryFee02,
    destination02,
    extraFee02);

Console.WriteLine(center.AddShipment(expressShipment)
    ? "Shipment added successfully."
    : "Could not add shipment.");
#endregion

#region// International Shipment
Console.WriteLine("\nEnter International Shipment Data");

Console.Write("Tracking code: ");
string trackingCode03 = Console.ReadLine();

Console.Write("Description: ");
string description03 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight03 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee03 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city03 = Console.ReadLine();

Console.Write("Street: ");
string street03 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber03 = int.Parse(Console.ReadLine());

DeliveryAddress destination03 =
    new DeliveryAddress(city03, street03, buildingNumber03);

Console.Write("Destination country: ");
string destinationCountry = Console.ReadLine();

Console.Write("Customs fee: ");
decimal customsFee = decimal.Parse(Console.ReadLine());

InternationalShipment internationalShipment =
    new InternationalShipment(
        trackingCode03,
        description03,
        weight03,
        deliveryFee03,
        destination03,
        destinationCountry,
        customsFee);

Console.WriteLine(center.AddShipment(internationalShipment)
    ? "Shipment added successfully."
    : "Could not add shipment.");
#endregion


#region// Print shipments using the integer indexer
Console.WriteLine("\n--- All Shipments ---");

for (int i = 0; i < 3; i++)
{
    Shipment shipment = center[i];

    if (shipment != null)
    {
        
        Console.WriteLine( "------------------------------");
        Console.WriteLine($"Shipment added successfully");
        Console.WriteLine( "------------------------------");
        
          
    }
}


#endregion





#region //Call DeliveryHelper.PrintShipmentDetails() for each shipment.
Console.WriteLine("=================================");
Console.WriteLine("Print Using DeliveryHelper");
DeliveryHelper helper = new DeliveryHelper();

foreach (Shipment shipment in center)
{
    helper.PrintShipmentDetails(shipment);
    Console.WriteLine("Shipment printed successfully");
    Console.WriteLine( "==============================");
}
#endregion





#region // Demonstrate both versions of UpdateWeight().
Console.Write("Do you want to update weight? (y/n): ");
string answer = Console.ReadLine();

if (answer == "y")
{
    Shipment shipment = new Shipment(trackingCode);
    Console.Write("Enter tracking code: ");
    string trackingCode01 = Console.ReadLine();
    Shipment shipmentToUpdate = center[trackingCode01];
    if (shipmentToUpdate == null)
    {
        Console.WriteLine("Shipment not found.");
    }
    else
    {
        Console.WriteLine($"original weight: {shipmentToUpdate.Weight}");
        Console.Write("Enter new weight: ");
        decimal newWeight = decimal.Parse(Console.ReadLine());

        Console.WriteLine($"Updating weight After Update ...{newWeight}");
        Console.WriteLine("==============================");
        shipmentToUpdate.UpdateWeight(newWeight);
        shipmentToUpdate.PrintShipment();
    }
}
#endregion