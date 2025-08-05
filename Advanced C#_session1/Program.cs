namespace Advanced_C__session1
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Range<int> intRange = new Range<int>(10, 20);
            Console.WriteLine($"Integer Range: {intRange.Min} to {intRange.Max}");
            Console.WriteLine($"Is 15 in range? {intRange.IsInRange(15)}");
            Console.WriteLine($"Is 5 in range? {intRange.IsInRange(5)}");
            Console.WriteLine($"Length of range: {intRange.Length()}");

            Range<double> doubleRange = new Range<double>(5.5, 10.5);
            Console.WriteLine($"\nDouble Range: {doubleRange.Min} to {doubleRange.Max}");
            Console.WriteLine($"Is 7.2 in range? {doubleRange.IsInRange(7.2)}");
            Console.WriteLine($"Is 15.1 in range? {doubleRange.IsInRange(15.1)}");
            Console.WriteLine($"Length of range: {doubleRange.Length()}");
        }
    }
}
