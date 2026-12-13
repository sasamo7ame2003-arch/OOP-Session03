using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class ExpressShipment : Shipment
    {
        #region Fields

        private decimal ExtraFeeField;

        #endregion

        #region Properties

        public decimal ExtraFee
        {
            get { return ExtraFeeField; }
            set
            {
                if (value >= 0)
                    ExtraFeeField = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
            }
        }

        #endregion

        #region Constructor

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            ExtraFee = extraFee;
        }

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }

        #endregion




    }
}
