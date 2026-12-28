namespace Things.Data.Entities;

public class CartLineOption
{
    public int Id { get; set; }

    public int CartLineId { get; set; }

    public int OptionItemId { get; set; }

    public  CartLine CartLine { get; set; } = null!;

    public  OptionItem OptionItem { get; set; } = null!;
}
