using System;
using System.Collections.Generic;
using System.Text;

namespace C48_G04_OOP01
{
    internal struct DeliveryCenter
    {
        #region Fields

        private Shipment[] shipments;

        #endregion

        #region Constructors

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }

        #endregion

        #region Indexers

        public Shipment this[int index]
        {
            get
            {
                EnsureInitialized();

                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return default;
            }

            set
            {
                EnsureInitialized();

                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                EnsureInitialized();

                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }

        #endregion

        #region Methods

        public bool AddShipment(Shipment shipment)
        {
            EnsureInitialized();

            // Prevent adding a default or invalid shipment.
            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(
                    shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        private void EnsureInitialized()
        {
            if (shipments is null)
                shipments = new Shipment[10];
        }

        #endregion
    }
}
