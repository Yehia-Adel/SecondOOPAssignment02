using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondOOPAssignment
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private int customerFee;

        public int CustomerFee
        {
            get { return customerFee; }
            set
            {
                if (value > 0)
                {
                    customerFee = DeliveryFee + (Weight * 5) + value;
                }
            }
        }


        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }


        public InternationalShipment(
    string trackingCode,
    string description,
    int weight,
    int deliveryFee,
    string destination) :

    base(
        trackingCode,
        description,
        weight,
        deliveryFee
        , destination)
        {

        }
    }
}
