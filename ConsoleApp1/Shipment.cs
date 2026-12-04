using System;
using Assignment07;
using System;
using System.Collections.Generic;
using System.Text;
#region Q2. Create a Shipment struct
namespace Assignment07
{
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
                else
                    Console.WriteLine("Invalid weight, value not changed.");
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
                else
                    Console.WriteLine("Invalid delivery fee, value not changed.");
            }
        }

        public DeliveryAddress Destination { get; set; }





#endregion



#region //Update the Shipment Class 
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m); }
        }
        public virtual void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;    // Updates the shipment weight
        }
        public virtual void UpdateWeight(decimal newWeight, decimal extraPaking=50)
        {
            UpdateWeight(newWeight + extraPaking);
        }
#endregion




  #region Q:2. Add constructor overloading to Shipment

        public Shipment(string trackingCode)
        {

            this.trackingCode = "Unknown";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description,decimal weight, decimal deliveryFee, DeliveryAddress destination) : this(trackingCode)
        {

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            if (
               string.IsNullOrWhiteSpace(destination.City) ||
               string.IsNullOrWhiteSpace(destination.Street) ||
             destination.BuildingNumber <= 0)
            {
                Destination = default;
            }
            else
            {
                Destination = destination;
            }
        }


        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee; 
        }
        #endregion



 #region Q: 3. Add the following methods to Shipment: 
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code:{TrackingCode}");
            Console.WriteLine($"Description:{Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee:{DeliveryFee} EGP");
            Console.WriteLine($"Destination:{Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost:{EstimatedCost} EGP");
            Console.WriteLine("-------------------------------------------");

            
        }


        
    }

}
#endregion
