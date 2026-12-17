using C50_GSat_OOP02;
using C50_GSat_OOP03;
using C50_GSat_OOP04;
class Program
{
    static void Main(string[] args)
    {
        #region Part 01 

        #region Question1

        // a) What is Abstraction in Object-Oriented Programming?

        // answe: hiding unnecessary implementation details and showing only the essential features of an object.

        // b) Why is abstraction considered one of the four pillars of OOP?

        // answer: because it Reduces Complexity , Improves Security , Improves Maintainability, Increases Reusability

        #endregion

        #region Question2

        // a) What is the difference between an Abstract Class and an Interface?
        // answer:
        //  Abstract Class => Not fully implemented, Can contain abstract and non-abstract methods ,Can contain fields and constructors
        //  Interface => Abstraction 100% , Defines a contract that classes must implement , Cannot contain instance fields or constructors
        // 	A class can implement multiple interfaces , Used when different classes need to follow the same contract

        // b) When would you choose an Interface instead of an Abstract Class?
        // answer: Different classes need to share the same behavior but don't necessarily have a common parent
        // You need a class to implement multiple contracts
        //  You want to define what a class must do without forcing how it does it

        // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
        // answer : No, a class cannot inherit from multiple classes in C#
        // Yes, a class can implement multiple interfaces

        #endregion

        #endregion

        #region Part 02
        Driver driver = new Driver(1, "Ahmed Sayed", 01123360123);

        DeliveryCenter center01 = new DeliveryCenter("Cairo", driver);

        DeliveryAddress address01 = new DeliveryAddress("Cairo", "Nasr City", 10);

        StandardShipment standard01 = new StandardShipment(
            "ST01",
            "Books",
            5,
            50,
            address01
        );


        DeliveryAddress address02 = new DeliveryAddress("Giza", "Dokki", 20);

        ExpressShipment express01 = new ExpressShipment(
            "EX01",
            "Laptop",
            3,
            50,
            address02,
            30
        );

        DeliveryAddress address03 = new DeliveryAddress("Alexandria", "Miami", 15);

        InternationalShipment international01 = new InternationalShipment(
            "IN001",
            "Mobile",
            2,
            50,
            address03,
            "USA",
            100
        );

        center01.AddShipment(standard01);
        center01.AddShipment(express01);
        center01.AddShipment(standard01);

        center01.PrintAllShipments();

        Console.WriteLine("===============================================================================");

        ITrackable[] trackableShipments = new ITrackable[]{standard01, express01, international01 };
        IInsurable[] shipmentsInsurance = new IInsurable[] { standard01, express01, international01 };


        center01.PrintTrackingStatuses(trackableShipments);

        Console.WriteLine("===============================================================================");
        
        center01.PrintShipmentInsurance(shipmentsInsurance);



        #endregion
    }
}