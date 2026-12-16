## Part 0
after the first f10 the program has just started so first and second are still 0 after one more press of f10 the value of first becomes 5 after another press second's value becomes 5

| key | job|
|---|---|
| f5 | will execute the whole program or continue to a breakpoint or to the end of the program |
| shift + f5 | will stop the program |
| f11 | will enter the function in the current line |
| shift + f11 | will finish the execution of the function |
| f10 | will run the next line |

## Part 1
error CS0664

## Part 2
warning CS8618: Non-nullable property 'Description' must contain a non-null value when exiting constructor.

## Part 3
EXP 1:

Product testFries = new Product(grillHouse, "Fries", 1.250m);
Product copy = testFries;
copy.Price = 2.000m;
Console.WriteLine($"testFries: {testFries.Price}, copy: {copy.Price}");

testFries: 2.000, copy: 2.000
because both variables contain the same pointer so they are referring to the same object

EXP 2:

Product firstCola = new Product(grillHouse, "Cola", 0.750m);
Product secondCola = new Product(grillHouse, "Cola", 0.750m);
Product sameCola = firstCola;
Console.WriteLine(firstCola == secondCola);
Console.WriteLine(firstCola == sameCola);

False
True

false cuz first and second cola are not hte same they arte different ojects while first and same are equal cuz they refer to the same object

EXP 3:

int count = 3;
AddOne(count);
Console.WriteLine(count);

Product testBurger = new Product(grillHouse, "Classic Burger", 4.500m);
RaisePrice(testBurger);
Console.WriteLine(testBurger.Price);


void AddOne(int number)
{
    number = number + 1;
}

void RaisePrice(Product product)
{
    product.Price = product.Price + 0.500m;
}

3
5.000

int only contains the value so changing it in a function will change the int passed to it not the original one while the objects are changed since they are passed by reference not by value as int

EXP 4:

string firstName = "Fries";
string secondName = firstName;
secondName = "Cola";
Console.WriteLine($"firstName: {firstName}, secondName: {secondName}");

firstName: Fries, secondName: Cola

string contains a value like int but when we change the valuer and try to edit it it will create another string and change that one so the original string won't change

## Part 4

System.Collections.Generic.KeyNotFoundException: 'The given key 'Shawarma' was not present in the dictionary.'
menu shows 4 items in Local

## Part 5

2-
CustomerOrderStatus status = CustomerOrderStatus.Placed;
Console.WriteLine(status);
Console.WriteLine((int)status);

Output:
Placed
0

3-
Console.WriteLine((CustomerOrderStatus)9);

Output:
9
this shows that if a number is not in an enum then it won't be converted to one and it will stay as is 


warning CS8602: Dereference of a possibly null reference.
System.NullReferenceException: 'Object reference not set to an instance of an object.'


## Part 6
namespace MiniCart
{
    public class CartLine
    {
        public Product product { get; }
        public int Quantity { get;}
        public string? note { get; }
        public CartLine(Product product, int quantity, string? note)
        {
            this.product = product;
            this.note = note;
            if (quantity < 1)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            Quantity = quantity;
        }
        public List<ProductOption> Options { get; } = new List<ProductOption>();
        decimal UnitPrice 
        {
            get
            {
                decimal totalPrice = product.Price;
                foreach (ProductOption option in Options)
                {
                    totalPrice += option.ExtraPrice;
                }
                return totalPrice;
            }
        }
        public decimal Amount => UnitPrice * Quantity;
        public string Describe()
        {
            string description = $"{Quantity} x {product.Name}";
            if (Options.Count > 0)
            {
                List<string> options = new List<string>();

                description += " (";
                foreach (ProductOption option in Options)
                {
                    options.Add($"{option.Name}");
                }
                description += string.Join(", ", options);
                description += $")";
            }
            description += $": {Amount}";
            return description;
        }
    }
}


namespace MiniCart
{
    public class Cart
    {
        public Store store { get; }
        public List<CartLine> Lines = new List<CartLine>();
        public Cart(Store store)
        {
            this.store = store;
        }

        public void AddLine(CartLine line)
        {
            if (line.product.Store != store)
            {
                throw new ArgumentException("A cart holds products from one store only.");
            }
            if (line.product.IsSoldOut)
            {
                throw new ArgumentException($"{line.product.Name} is sold out.");
            }
            Lines.Add(line);
        }

        public decimal Subtotal
        {
            get
            {
                decimal subtotal = 0;
                foreach (CartLine line in Lines)
                {
                    subtotal += line.Amount;
                }
                return subtotal;
            }
        }
        public decimal Total => Subtotal + store.DeliveryFee;   
    }
}

## Part 7
CartLine for the first three items then DeliveryFeeLine

Print only knows the describe and the amount since they are included in the interface nothing more