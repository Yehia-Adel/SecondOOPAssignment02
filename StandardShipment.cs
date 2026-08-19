using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondOOPAssignment
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            int weight,
            int deliveryFee,
            string destination):

            base(
                trackingCode,
                description,
                weight,
                deliveryFee
                ,destination)
        {
            
        }
    }
}
