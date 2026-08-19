using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondOOPAssignment
{
    internal class ExpressShipment : Shipment
    {
        private int extraFee;

        public int ExtraFfee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                {
                    extraFee=DeliveryFee + (Weight*5)+value;
                    
                }
            }
        }


        public ExpressShipment(
            int extraFee,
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
            ExtraFfee = extraFee;
        }


    }
}
