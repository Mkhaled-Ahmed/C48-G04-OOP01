using System;

namespace C48_G04_OOP01
{
    internal struct Shipment
    {
        #region Fields
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        #endregion

        #region Constructors

        public Shipment(string trackingCode)
            : this(
                trackingCode,
                "Unknown",
                1,
                50m,
                default)
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            // Start with valid default values.
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50m;
            Destination = destination;

            // Use properties to apply validation.
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        #endregion

        #region Properties

        public string TrackingCode
        {
            get => trackingCode;

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get => description;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public double Weight
        {
            get => weight;

            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFee;

            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost =>
            DeliveryFee + ((decimal)Weight * 5m);

        #endregion

        #region Methods

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee:C}");
            Console.WriteLine(
                $"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:C}");
        }

        #endregion
    }
}