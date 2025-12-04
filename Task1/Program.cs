namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle r = new Rectangle();

            r.Length = 15;
            r.Breadth = 10;

            Console.WriteLine("Area: " + r.GetArea());
            Console.WriteLine("Perimeter: " + r.GetPerimeter());
            Console.WriteLine(r.ShowDetails());

        }
    }
}