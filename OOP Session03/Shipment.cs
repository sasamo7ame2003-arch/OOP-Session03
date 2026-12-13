using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
     public class Shipment
     {
        #region Fields

        private string TrackingCodeField;
        private string DescriptionField;
        private decimal WeightField;
        private decimal DeliveryFeeField;

        #endregion

        #region Properties

        public string TrackingCode
        {
            get { return TrackingCodeField; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    TrackingCodeField = value;
            }
        }

        public string Description
        {
            get { return DescriptionField; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DescriptionField = value;
            }
        }

        public decimal Weight
        {
            get { return WeightField; }
            set
            {
                if (value > 0)
                    WeightField = value;
            }
        }


        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }


        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = newWeight + extraPackingWeight;
            }
        }
        public decimal DeliveryFee
        {
            get { return DeliveryFeeField; }
            private set
            {
                if (value > 0)
                    DeliveryFeeField = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        #endregion

        #region Constructors

        public Shipment(string trackingCode)
            : this(
                trackingCode,
                "Unknown",
                1m,
                50m,
                new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCodeField = "Unknown";
            DescriptionField = "Unknown";
            WeightField = 1m;
            DeliveryFeeField = 50m;

            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        #endregion

        #region Methods

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        #endregion

    }
}
