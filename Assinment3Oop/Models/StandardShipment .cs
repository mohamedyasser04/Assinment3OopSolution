using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment3Oop.Models
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
           : base(trackingCode, description, weight, deliveryFee, destination)
        { }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }
}
