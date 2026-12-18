using System.Diagnostics.Contracts;
using System.Drawing;
using System.Numerics;
using System.Reflection.Metadata;
using System.Timers;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1


            //a) What is Abstraction in Object-Oriented Programming?

            //  Abstraction is the process of hiding implementation details and showing only the essential features of an object

            //  //b) Why is abstraction considered one of the four pillars of OOP?

            //  Abstraction is one of the four pillars of OOP because it reduces complexity by hiding implementation details and showing only essential features, making code easier to use and maintain

            #endregion
            #region Question2

            //  //a) What is the difference between an Abstract Class and an Interface?

            //  Abstract Class

            //   Can contain fields

            //   Can have constructors

            //Can contain implemented and abstract methods

            // A class can inherit from only one abstract class


            //  Interface
            //  Cannot contain instance fields.

            //  Defines a contract that classes must follow.
            //  Cannot have instance constructors.          
            //class can implement multiple interfaces.



            //  //b) When would you choose an Interface instead of an Abstract Class?
            //  I would choose an Interface when different classes need to implement the same functionality, but they do not share a common base class
            //  ///c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //  class cannot inherit from multiple abstract classes.It can inherit from only one class.
            // class can implement multiple interfaces.


            #endregion

            #region Question3 




            DeliveryCenter center = new DeliveryCenter();

            center.CenterName = ReadRequiredText("Enter Center Name: ");


            Driver driver = new Driver();

            driver.DriverId = (int)ReadPositiveDecimal("Enter Driver ID: ");

            driver.FullName = ReadRequiredText("Enter Driver Full Name: ");

            driver.PhoneNumber = ReadRequiredText("Enter Driver Phone Number: ");

            center.Driver = driver;

            Console.WriteLine("\n Standard Shipment ");

            ReadCommonShipmentData(
                out string code1,
                out string desc1,
                out decimal weight1,
                out decimal fee1,
                out DeliveryAddress address1);

            StandardShipment standard = new StandardShipment(
                code1, desc1, weight1, fee1, address1);

            Console.WriteLine("\nExpress Shipment");

            ReadCommonShipmentData(
                out string code2,
                out string desc2,
                out decimal weight2,
                out decimal fee2,
                out DeliveryAddress address2);

            decimal extraFee = ReadNonNegativeDecimal("Enter Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                code2, desc2, weight2, fee2, address2, extraFee);

            Console.WriteLine("\nInternational Shipment ");

            ReadCommonShipmentData(
                out string code3,
                out string desc3,
                out decimal weight3,
                out decimal fee3,
                out DeliveryAddress address3);

            string country = ReadRequiredText("Enter Destination Country: ");

            decimal customsFee = ReadNonNegativeDecimal("Enter Customs Fee: ");

            InternationalShipment international =
                new InternationalShipment(
                    code3,
                    desc3,
                    weight3,
                    fee3,
                    address3,
                    country,
                    customsFee);

            PriorityInternationalShipment priority =
                  new PriorityInternationalShipment(
                 code3,
                 desc3,
                 weight3,
                 fee3,
                 address3,
                 country,
                  customsFee);

            priority.GenerateCustomsReport();

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


               Shipment[] shipments =
               { 
                  standard,
                   express,
                   international
              };


           

            foreach (Shipment item in shipments)
            {
                item.PrintShipment();
            }

            Console.WriteLine("\n Printing Shipment Details Using Helper ");

            DeliveryHelper.PrintShipmentDetails(standard);

            DeliveryHelper.PrintShipmentDetails(express);

            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("\n All Shipments ");

            center.PrintAllShipments();


            center.PrintTrackingStatuses();

            DeliveryReport report = new DeliveryReport();

            IInsurable[] insurableShipments =
                {
                 standard,
                 express,
                 international
                };

            foreach (IInsurable item in insurableShipments)
            {
                report.PrintInsurance(item);
            }

            ITrackable[] trackableShipments =
             {
                 standard,
                 express,
                 international
             };


            foreach (ITrackable item in trackableShipments)
            {
                report.PrintShipment(item);
            }


            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG");

            // 
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG");

            Console.Write("\nEnter Tracking Code to Search: ");

            string searchCode = ReadRequiredText("");

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");

            string removeCode = ReadRequiredText("");

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("Shipment removed successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\n Remaining Shipments ");

            center.PrintAllShipments();
        }

        static void ReadCommonShipmentData(
            out string trackingCode,
            out string description,
            out decimal weight,
            out decimal deliveryFee,
            out DeliveryAddress destination)
        {
            trackingCode = ReadRequiredText("Enter Tracking Code: ");

            description = ReadRequiredText("Enter Description: ");

            weight = ReadPositiveDecimal("Enter Weight: ");

            deliveryFee = ReadPositiveDecimal("Enter Delivery Fee: ");

            Console.WriteLine("\nEnter Destination Address:");

            string city = ReadRequiredText("Enter City: ");

            string street = ReadRequiredText("Enter Street: ");

            int buildingNumber;

            while (true)
            {
                Console.Write("Enter Building Number: ");

                if (int.TryParse(Console.ReadLine(), out buildingNumber))
                    break;

                Console.WriteLine("Invalid Building Number.");
            }

            destination = new DeliveryAddress(
                city, street, buildingNumber);
        }

        static string ReadRequiredText(string message)
        {
            string value;

            do
            {
                Console.Write(message);

                value = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Value cannot be empty.");

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Value must be greater than 0.");
            }
        }

        static decimal ReadNonNegativeDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Value must be 0 or greater.");
            }
        }



        #endregion


    }
}
    