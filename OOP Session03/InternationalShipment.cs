using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class InternationalShipment : Shipment,ITrackable,IInsurable
    {
        #region Fields

        private string DestinationCountryField = "Unknown";
        private decimal CustomsFeeField;

        #endregion

        #region Properties

        public string DestinationCountry
        {
            get { return DestinationCountryField; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DestinationCountryField = value;
            }
        }

        public decimal CustomsFee
        {
            get { return CustomsFeeField; }
            set
            {
                if (value >= 0)
                    CustomsFeeField = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        #endregion

        #region Constructor

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Generating Customs Report...");
        }
        public string GetTrackingStatus()
        {
            return "Delivered";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        #endregion



    }
}