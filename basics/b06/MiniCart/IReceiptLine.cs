namespace MiniCart;

public interface IReceiptLine
{
    string Describe();
    decimal Amount { get; }
}
