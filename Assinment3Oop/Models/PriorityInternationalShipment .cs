using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment3Oop.Models
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY Customs Report for {TrackingCode} to {DestinationCountry}. Fast Track!");
        }
    }
}
