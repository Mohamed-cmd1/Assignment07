using Assignment07;

namespace Assignment07
{
    public class ExpressShipment : Shipment
    {
        private  decimal _extraFee;

            //Every derived class calls the base Shipment constructor with base(...) instead of repeating its initialization code. 
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)   
            

        {
            base.PrintShipment();
            ExtraFee = extraFee;
        }

        public  decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value > 0)
                    _extraFee = value;
                else
                    Console.WriteLine("Invalid extra fee, value not changed.");
            }
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m)+ExtraFee; }
        }
        public override void PrintShipment()
        {
            base.PrintShipment(); 
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
        
    }
}