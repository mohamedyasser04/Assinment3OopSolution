using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment3Oop.Models
{
    public class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
            Console.WriteLine(new string('-', 50));
        }
    }
}
