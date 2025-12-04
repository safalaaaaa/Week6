namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // PART 1: Selection / Projection (LINQ Select)

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            var squaredNumbers = numbers.Select(n => n * n);

            Console.WriteLine("Squared Numbers:");
            foreach (var num in squaredNumbers)
            {
                Console.WriteLine(num);
            }



            // PART 2: Filtering (Where)
            // Bookstore filtering premium books > Rs. 1000

            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Programming", Price = 1150 },
                new Book { Title = "Advanced AI", Price = 1500 },
                new Book { Title = "Data Science Handbook", Price = 1400 },
                new Book { Title = "Basic Math", Price = 500 }
            };

            var premiumBooks = books.Where(b => b.Price > 1600);

            Console.WriteLine("\nPremium Books (Price > Rs. 1600):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }



            // PART 3: Sorting (OrderBy)
            // Islington College awarding top 10 students
            // Sort their names alphabetically

            List<Student> students = new List<Student>
            {
                new Student { Name = "Safala" },
                new Student { Name = "Pravesh" },
                new Student { Name = "Ram" },
                new Student { Name = "yuna" },
                new Student { Name = "Sarina" },
                new Student { Name = "Niraj" },
                new Student { Name = "Moonsoon" },
                new Student { Name = "Samrat" },
                new Student { Name = "Sita" },
                new Student { Name = "Sam" }
            };

            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("\nStudents Sorted Alphabetically:");
            foreach (var s in sortedStudents)
            {
                Console.WriteLine(s.Name);
            }
        }
    }

    //  SUPPORTING CLASSES 

    class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }
}
    

