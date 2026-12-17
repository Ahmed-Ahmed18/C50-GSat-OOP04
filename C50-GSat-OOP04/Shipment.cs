using C50_GSat_OOP02;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal abstract class Shipment
    {
        private string trackingCode;
        private string description;

        private decimal weight;

        private decimal deliveryFee;
        public DeliveryAddress Destination { get; private set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }

            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = (decimal)value;
                }

            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }

            }
        }


        public abstract decimal EstimatedCost { get;}


        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress(default!, default!, default))
        {

        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void UpdateWeight(decimal newWeight)
        {
            Console.WriteLine($"Orignal weigtt:{Weight}");

            if (newWeight > 0)
            {
                Weight = newWeight;
            }
            Console.WriteLine($"Orignal weigtt:{Weight}");
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            Console.WriteLine($"Orignal weigtt:{Weight}");

            if (newWeight > 0 && extraPackingWeight >=0)
            {
                Weight = newWeight + extraPackingWeight;
            }
            Console.WriteLine($"Orignal weigtt:{Weight}");
        }


        public abstract void PrintShipment();

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Generating Customs Report...");
        }
    }
}
