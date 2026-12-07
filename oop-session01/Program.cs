
using System;
using System.ComponentModel;
using System.Net.NetworkInformation;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session01
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }
    public struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }
        }
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value.Trim();
                }
            }
        }
        public double Weight
        {
            get
            {
                return _weight;
            }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get
            {
                return _deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }
        public Shipment(string trackingCode)
        {
            _trackingCode = "INVALID-CODE";
            _description = "Unknown";
            _weight = 1.0;
            _deliveryFee = 50m;

            Destination = new DeliveryAddress(
                "Cairo", "Default Street", 1
            );

            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode.Trim();
            }
        }
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            _trackingCode = "INVALID-CODE";
            _description = "Unknown";
            _weight = 1.0;
            _deliveryFee = 50m;

            Destination = destination;

            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode.Trim();
            }

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }

    public struct DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;
        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    return default(Shipment);
                }

                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _count)
                {
                    _shipments[index] = value;
                }
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return default(Shipment);
                }

                string target = trackingCode.Trim();

                for (int i = 0; i < _count; i++)
                {
                    if (string.Equals(
                        _shipments[i].TrackingCode,
                        target,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }

                return default(Shipment);
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
            {
                _shipments = new Shipment[10];
            }
            if (_count >= _shipments.Length)
            {
                return false;
            }

            _shipments[_count] = shipment;
            _count++;

            return true;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 01: Theoretical Questions

            // Q1
            // a) Copying a struct copies its values.
            // b) Copying a class copies its reference.
            // c) Structs can contain reference types, so a struct copy
            //    does not always create a completely independent copy.

            // Q2
            // a) a) Problems:
            //1.Public fields allow direct access and modification from anywhere.
            //2.No validation is applied to prevent invalid values.
            //3.The struct cannot control how its data is modified.
            //4. Invalid object states can be created, such as negative weight or delivery fee.
            //b)
            //Using private fields and public properties improves encapsulation by:
            //1. Hiding internal data from direct access.
            //2. Controlling how data is accessed and modified.
            //3. Applying validation inside setters to reject invalid values.
            //4. Protecting the object from entering an invalid state.



            // Create Delivery Center
            DeliveryCenter center = new DeliveryCenter();

            // Add 3 Shipments
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Enter Shipment " + i + " Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = 0;
                double.TryParse(Console.ReadLine(), out weight);

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = 0;
                decimal.TryParse(Console.ReadLine(), out deliveryFee);

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = 0;
                int.TryParse(Console.ReadLine(), out buildingNumber);

                DeliveryAddress address = new DeliveryAddress(
                    city, street, buildingNumber
                );

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                bool added = center.AddShipment(shipment);

                if (added)
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery center is full.");
                }

                Console.WriteLine();
            }

            // Display All Shipments
            Console.WriteLine("All Shipments");
            Console.WriteLine("---");

            for (int i = 0; i < 3; i++)
            {
                Shipment shipment = center[i];

                shipment.PrintShipment();

                Console.WriteLine("---");
            }

            // Search Shipment
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine("Shipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }

            // Struct Copy Test
            Console.WriteLine();
            Console.WriteLine("Struct Copy Test");

            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());
        }
    }
}
