using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment3Oop.Models
{
    public class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
           : base(trackingCode, description, weight, deliveryFee, destination)
        { }
    }
}
