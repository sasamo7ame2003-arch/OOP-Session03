using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class StandardShipment : Shipment
    {
        #region Constructor

        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
        }

        #endregion
    }
}
