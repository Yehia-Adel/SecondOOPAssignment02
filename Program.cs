namespace SecondOOPAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 : Theoretical Questions
            //Question 1
            //a- class is a reference type, support all OOP principles, new keyword is for create object
            //struct is a value type, support only encapsulation principle, new keyword is for choose constructor

            //Question 2
            //a-Shipment is the parent class
            //b-ExpressShipment is the child
            //c-one member: TrackingCode
            //d-better for clean code and for polymorphism




            //Part 02 : Practical
            //Smart Delivery Management System
            string trackingCode;
            string description;
            int weight;
            int deliveryFee;
            string destination;
            int index = 2;


            DeliveryCenter deliveryCenter = new DeliveryCenter(index,"centerName1");
            StandardShipment standardShipment=new StandardShipment("123abd","T-shirt",150,55,"street111");
            ExpressShipment expressShipment = new ExpressShipment(50, "456abd", "T-shirt2", 155, 60, "street222");
            InternationalShipment internationalShipment = new InternationalShipment("789abd", "T-shirt3", 160, 70, "street333");

            //do
            //{
            //    Console.WriteLine("Enter Tracking Code:");
            //    trackingCode = Console.ReadLine();
            //} while (string.IsNullOrWhiteSpace(trackingCode));

            //do
            //{
            //    Console.WriteLine("Enter Description:");
            //    description = Console.ReadLine();
            //} while (string.IsNullOrWhiteSpace(description));

            //do
            //{
            //    Console.WriteLine("Enter Weight:");
            //} while (!int.TryParse(Console.ReadLine(), out weight) || weight < 0);

            //do
            //{
            //    Console.WriteLine("Enter DeliveryFee:");
            //} while (!int.TryParse(Console.ReadLine(), out deliveryFee) || deliveryFee < 0);

            //do
            //{
            //    Console.WriteLine("Enter destination:");
            //    destination = Console.ReadLine();
            //} while (string.IsNullOrWhiteSpace(destination));


            for(int i = 0; i < index; i++)
            {
                do
                {
                    Console.WriteLine("Enter Tracking Code:");
                    trackingCode = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(trackingCode));

                do
                {
                    Console.WriteLine("Enter Description:");
                    description = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(description));

                do
                {
                    Console.WriteLine("Enter Weight:");
                } while (!int.TryParse(Console.ReadLine(), out weight) || weight < 0);

                do
                {
                    Console.WriteLine("Enter DeliveryFee:");
                } while (!int.TryParse(Console.ReadLine(), out deliveryFee) || deliveryFee < 0);

                do
                {
                    Console.WriteLine("Enter destination:");
                    destination = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(destination));

                Shipment shipment=new Shipment(trackingCode,description,weight,deliveryFee,destination);
                deliveryCenter.AddShipment(shipment, i);
            }
            Console.WriteLine("-------------");
            deliveryCenter.PrintAllShipments();

        }
    }
}
