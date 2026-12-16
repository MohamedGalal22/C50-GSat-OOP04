using OOPSession02;

namespace OOPSession04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 — Theoretical Questions
            #region Q1 Abstraction

            //a) What is Abstraction in Object - Oriented Programming?
            // Answer: Abstraction is a concept that focuses on hiding the complex implementation details of a system and
            // exposing only the essential features or functionalities to the user.
            // It allows developers to create simplified models of real-world entities, enabling them to work with objects at
            // a higher level of abstraction without needing to understand the intricate workings behind them.

            //b) Why is abstraction considered one of the four pillars of OOP ? 
            // Answer: Abstraction is considered one of the four pillars of OOP because it promotes modularity, reusability,
            // and maintainability in software design. By abstracting away unnecessary details, developers can focus on
            // the essential aspects of an object or system, making it easier to understand, modify, and extend the codebase.
            // It also helps in creating clear interfaces and contracts between different components of a system.
            #endregion

            #region Q2 Abstract Classes vs. Interfaces

            //a) What is the difference between an Abstract Class and an Interface?
            // Answer: An [Abstract Class] is a class that cannot be instantiated and may contain both abstract methods
            // (without implementation) and concrete methods (with implementation).
            // An [Interface] is a contract that defines a set of methods that a class must implement,
            // but it cannot contain any implementation details.

            //b) When would you choose an Interface instead of an Abstract Class?
            // Answer: You would choose an Interface instead of an Abstract Class when you want to define a contract that
            // multiple classes can implement, regardless of their position in the class hierarchy.
            // Interfaces are ideal for defining common behaviors that can be shared across unrelated classes,
            // promoting flexibility and allowing for multiple inheritance of behavior.

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces? 
            // Answer: No, a class cannot inherit from multiple abstract classes in most programming languages that support OOP,
            // but it can implement multiple interfaces.
            #endregion

            //Part 02 — Practical

            // Main() Checklist
            // a.Create one StandardShipment.
            DeliveryCenter center = new DeliveryCenter("Minya Hub");
            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Tahrir St", 42);
            StandardShipment standardShipment = new StandardShipment("SH001", "Books", 3.5, 40M, standardAddress);

            // b. Create one ExpressShipment
            DeliveryAddress expressAddress = new DeliveryAddress("Alexandria", "Corniche Rd", 15);
            ExpressShipment expressShipment = new ExpressShipment("SH002", "Urgent Documents", 1.5, 60M, expressAddress, 25M);

            // c. Create one InternationalShipment
            DeliveryAddress intlAddress = new DeliveryAddress("Berlin", "Unter den Linden", 77);
            InternationalShipment internationalShipment = new InternationalShipment("Germany", 120M, "SH003", "Electronics", 4.0, 150M, intlAddress);

            // d. Add all shipments to the DeliveryCenter
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            // e. Print all shipment details
            center.PrintAllShipments();

            // f. Print the tracking status of every shipment
            DeliveryReport.PrintShipment(standardShipment);
            DeliveryReport.PrintShipment(expressShipment);
            DeliveryReport.PrintShipment(internationalShipment);

            // g. Print the insurance cost of every shipment
            DeliveryReport.PrintInsurance(standardShipment);
            DeliveryReport.PrintInsurance(expressShipment);
            DeliveryReport.PrintInsurance(internationalShipment);

            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
            ITrackable[] trackableShipments =
            [
                standardShipment,
                expressShipment,
                internationalShipment
            ];

            foreach (ITrackable item in trackableShipments)
            {
                DeliveryReport.PrintShipment(item);
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values
            IInsurable[] insurableShipments =
            [
                standardShipment,
                expressShipment,
                internationalShipment
            ];

            foreach (IInsurable item in insurableShipments)
            {
                DeliveryReport.PrintInsurance(item);
            }
        }
    }
}
