using System;
using System.Collections.Generic;
using System.Text;
using Assignment07;

namespace Assignment07
{
    public class DeliveryHelper  
    {
        public virtual void PrintShipmentDetails(Shipment shipment)
        {

            shipment.PrintShipment();
        }

    }
}
