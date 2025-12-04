
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace Task_5
    {
        internal class Program
        {
            static void Main(string[] args)
            {

                // PART 1: Aggregation Operators

                List<CashierSales> salesList = new List<CashierSales>
            {
                new CashierSales { CashierName = "Safala", Sales = 3000 },
                new CashierSales { CashierName = "Sita", Sales = 2000 },
                new CashierSales { CashierName = "Rita", Sales = 16000 },
                new CashierSales { CashierName = "Hari", Sales = 25000 }
            };

                int totalCashiers = salesList.Count();
                double totalSales = salesList.Sum(s => s.Sales);
                double highestSales = salesList.Max(s => s.Sales);
                double lowestSales = salesList.Min(s => s.Sales);
                double averageSales = salesList.Average(s => s.Sales);

                Console.WriteLine("----- Supermarket Sales Report -----");
                Console.WriteLine("Total Cashiers: " + totalCashiers);
                Console.WriteLine("Total Sales: Rs. " + totalSales);
                Console.WriteLine("Highest Sales: Rs. " + highestSales);
                Console.WriteLine("Lowest Sales: Rs. " + lowestSales);
                Console.WriteLine("Average Sales: Rs. " + averageSales);



                // PART 2: Quantifier Operators (Any / All)

                List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Ramesh", Age = 19 },
                new Applicant { Name = "Sarina", Age = 20 },
                new Applicant { Name = "Karan", Age = 17 },
                new Applicant { Name = "Lisa", Age = 22 }
            };

                bool anyUnder18 = applicants.Any(a => a.Age < 18);
                bool allAbove16 = applicants.All(a => a.Age > 16);

                Console.WriteLine("\n----- Election Commission Report -----");
                Console.WriteLine("Any applicant under 18? " + anyUnder18);
                Console.WriteLine("Are all applicants above 16? " + allAbove16);



                // PART 3: Element Operators (First, Last, FirstOrDefault)

                List<Music> songs = new List<Music>
            {
                new Music { Title = "Song A", Duration = 180 },  // 3 min
                new Music { Title = "Song B", Duration = 250 },  // 4.1 min
                new Music { Title = "Song C", Duration = 300 },  // 5 min
                new Music { Title = "Song D", Duration = 120 }   // 2 min
            };

                var firstSong = songs.First();
                var lastSong = songs.Last();
                var firstAbove4Min = songs.First(s => s.Duration > 240); // 4 min = 240 sec
                var firstAbove10Min = songs.FirstOrDefault(s => s.Duration > 600); // 10 min = 600 sec

                Console.WriteLine("\n----- Music App Report -----");
                Console.WriteLine("First Song: " + firstSong.Title);
                Console.WriteLine("Last Song: " + lastSong.Title);
                Console.WriteLine("First Song > 4 minutes: " + firstAbove4Min.Title);

                if (firstAbove10Min == null)
                    Console.WriteLine("No song longer than 10 minutes.");
                else
                    Console.WriteLine("Song > 10 minutes: " + firstAbove10Min.Title);
            }
        }

        // SUPPORTING CLASSES 

        class CashierSales
        {
            public string CashierName { get; set; }
            public double Sales { get; set; }
        }

        class Applicant
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

        class Music
        {
            public string Title { get; set; }
            public int Duration { get; set; } // in seconds
        }
    }

