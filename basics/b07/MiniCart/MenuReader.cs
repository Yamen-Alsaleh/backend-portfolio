namespace MiniCart;

public class MenuReader
{
    private readonly List<Product> _products;

    public MenuReader(List<Product> products)
    {
        _products = products;
    }

    public async Task<List<Product>> ReadMenu(Store store)
    {
        await Task.Delay(1000);

        if (store.IsPaused)
        {
            throw new InvalidOperationException($"{store.Name} has paused its orders.");
        }

        return _products.Where(product => product.Store == store).ToList();
    }
}
