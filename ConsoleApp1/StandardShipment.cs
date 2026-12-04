
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public class StandardShipment : Shipment
    {
            //Every derived class calls the base Shipment constructor with base(...) instead of repeating its initialization code. 
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)   
            

        {
            base.PrintShipment();
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m) ; }
        }
        
    }

}
