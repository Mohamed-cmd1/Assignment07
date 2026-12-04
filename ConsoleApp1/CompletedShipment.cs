using Assignment07;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode) : base(trackingCode)
        {
        }

        public int MyProperty { get; set; } 
    }
}
