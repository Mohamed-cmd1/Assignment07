using Assignment07;

namespace Assignment07
{
    public class DeliveryCenter
    {
        private string centerName;
        private Shipment[] shipments;

        

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }
        public Driver Driver { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null ||
                string.IsNullOrWhiteSpace(shipment.TrackingCode))
            {
                return false;
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }



 #region   //Modify PrintAllShipments()
        public virtual void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                    shipment.PrintShipment();   
            }
        }
        #endregion


































        public System.Collections.Generic.IEnumerator<Shipment> GetEnumerator()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                    yield return shipment;
            }
        }

    }
}