using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondOOPAssignment
{
    internal class Shipment
    {

        private string trackingCode;
        private string description;
        private int weight;
        private int deliveryFee;
        public string Destination { get; set; }
        public int EstimatedCost { get; init; }
        public Shipment(string trackingCode)
        {
            this.trackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            EstimatedCost = DeliveryFee + (Weight * 5);
        }

        public Shipment(
            string trackingCode,
            string description,
            int weight,
            int deliveryFee,
            string destination
            )
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            EstimatedCost = DeliveryFee + (Weight * 5);

        }

        public int DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public int Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public void UpdateDeliveryFee(int newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}\nDescription: {Description}\nWeight: {Weight}\nDeliveryFee: {DeliveryFee}\nDestination: {Destination}");
        }





    }
}
