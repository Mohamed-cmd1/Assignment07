using Assignment07;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public class InternationalShipment : Shipment
    {
         //Every derived class calls the base Shipment constructor with base(...) instead of repeating its initialization code. 
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)    
            
            
            

        {
            base.PrintShipment();
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        private string destinationCountry;

        public string DestinationCountry
        {
            get {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        private decimal customsFee;

        public   decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value; 
                else
                    Console.WriteLine("Invalid customs fee, value not changed.");
            }
        }
        public override decimal EstimatedCost
        {
            get { return  DeliveryFee + ((decimal)Weight * 5m) + CustomsFee ; }
        }
        public override void PrintShipment()
        {
            base.PrintShipment();

            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
        
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Shipment {TrackingCode} to {DestinationCountry} has a customs fee of {CustomsFee} EGP.");
        }
    }
}
