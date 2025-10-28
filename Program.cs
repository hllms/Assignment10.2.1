namespace Assignment10._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 2, -1, 3, -3, 10, -200 };
            var result_pos = (from num in numbers
                            where num >= 0
                            select num).ToList();
            Console.WriteLine($"[{string.Join(", ", result_pos)}]");

        }
    }
}
