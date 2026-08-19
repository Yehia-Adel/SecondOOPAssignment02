using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondOOPAssignment
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        public string CenterName { get; set; }
        public DeliveryCenter(int size,string centerName)
        {
            CenterName = centerName;
            while (size < 0)
            {
                Console.WriteLine("Enter a valid size:");
            }
            shipments = new Shipment[size];
        }

        public Shipment this[int index]
        {
            get
            {
                return shipments[index];
            }
            set
            {
                shipments[index] = value;
            }

        }

        public void AddShipment(Shipment shipment, int index)
        {
            shipments[index] = shipment;
        }

        public bool RemoveShipment(string code)
        {
            for(int i=0;i<shipments.Length;i++)
            {
                if (shipments[i] !=null && shipments[i].TrackingCode == code)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    sb.AppendLine($"Tracking Code: {shipments[i].TrackingCode}");
                    sb.AppendLine($"Descripiton: {shipments[i].Description}");
                    sb.AppendLine($"Destination: {shipments[i].Destination}");
                    sb.AppendLine($"Weight: {shipments[i].Weight}");
                    sb.AppendLine($"DeliveryFee: {shipments[i].DeliveryFee}");
                    sb.AppendLine("----------------------");
                }
            }
            return sb.ToString();
        }

        public void PrintAllShipments()
        {
            Console.WriteLine(this.ToString());
        }

    }
}
