
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace Task_6
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                //  TOUR BOOKINGS LIST 
                List<TourBooking> bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Safala", Destination = "Itahari", Price = 18000, DurationInDay = 3, IsInternational = false },
                new TourBooking { CustomerName = "Bikash", Destination = "Thailand", Price = 55000, DurationInDay = 5, IsInternational = true },
                new TourBooking { CustomerName = "Hari", Destination = "Chitwan", Price = 14000, DurationInDay = 4, IsInternational = false },
                new TourBooking { CustomerName = "Kritika", Destination = "Dubai", Price = 65000, DurationInDay = 6, IsInternational = true },
                new TourBooking { CustomerName = "Ritesh", Destination = "Lumbini", Price = 54000, DurationInDay = 2, IsInternational = false }
            };

                //  FILTER 1: Tours above Rs. 10,000 
                var expensiveTours = bookings.Where(t => t.Price > 10000);

                Console.WriteLine("----- Tours Above Rs. 10,000 -----");
                foreach (var tour in expensiveTours)
                {
                    Console.WriteLine($"{tour.CustomerName} → {tour.Destination} → Rs. {tour.Price}");
                }

                // ------------------ FILTER 2: Tours more than 4 days ------------------
                var longTours = bookings.Where(t => t.DurationInDay > 8);

                Console.WriteLine("\n----- Tours Lasting More Than 8 Days -----");
                foreach (var tour in longTours)
                {
                    Console.WriteLine($"{tour.CustomerName} → {tour.Destination} → {tour.DurationInDay} days");
                }
            }
        }

        //  SUPPORTING CLASS 
        class TourBooking
        {
            public string CustomerName { get; set; }
            public string Destination { get; set; }
            public double Price { get; set; }
            public int DurationInDay { get; set; }
            public bool IsInternational { get; set; }
        }
    }
