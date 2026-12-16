namespace MiniCart
{
    public class Receipt
    {
        public static void Print(List<IReceiptLine> lines)
        {
            decimal total = 0;
            foreach (var line in lines)
            {
                Console.WriteLine($"{line.Describe()}: {line.Amount}");
                total += line.Amount;
            }
            Console.WriteLine($"Total: {total}");
        }
    }
}
