namespace MiniCart
{
    public class Receipt
    {
        public static void Print(List<IReceiptLine> lines)
        {
            decimal total = lines.Sum(line => line.Amount);
            foreach (var line in lines)
                Console.WriteLine($"{line.Describe()}: {line.Amount}");
            
            Console.WriteLine($"Total: {total}");
        }
    }
}
