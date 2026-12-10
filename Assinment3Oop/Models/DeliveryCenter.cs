using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment3Oop.Models
{
    public class DeliveryCenter
    {
        public string CenterName { get; set; }

       
        public Driver Driver { get; set; }

        private Shipment[] shipments;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get => (index >= 0 && index < shipments.Length) ? shipments[index] : null;
            set { if (index >= 0 && index < shipments.Length) shipments[index] = value; }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[shipments.Length - 1] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Delivery Center");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "No Driver Assigned")}\n");
            Console.WriteLine(new string('-', 60));

            foreach (var shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine(new string('-', 60));
                }
            }
        }
    }
}
