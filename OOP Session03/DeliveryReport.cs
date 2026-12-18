using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {

            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine(shipment.CalculateInsurance());
        }
    }
}
