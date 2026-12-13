Console.WriteLine("Addis Eats");
Console.WriteLine(DateTime.Now.ToString("dd MMM yyyy"));
Console.WriteLine("CodeOps Module 4 — .NET track");

// Exercise 3: C# Data Types

string restaurantName = "Addis Eats";
int numberOfOrders = 25;
long totalCustomers = 150000L;
decimal foodPrice = 450.50m;
double deliveryDistance = 5.7;
bool isOpen = true;
char currencySymbol = 'B';
DateTime orderDate = DateTime.Now;

Console.WriteLine("\n--- Variable Types ---");
Console.WriteLine($"string: {restaurantName}");
Console.WriteLine($"int: {numberOfOrders}");
Console.WriteLine($"long: {totalCustomers}");
Console.WriteLine($"decimal: {foodPrice}");
Console.WriteLine($"double: {deliveryDistance}");
Console.WriteLine($"bool: {isOpen}");
Console.WriteLine($"char: {currencySymbol}");
Console.WriteLine($"DateTime: {orderDate}");

// Exercise 4: Receipt Formatting

decimal subtotal = 1480.5m;
decimal deliveryFee = 60m;
decimal total = subtotal + deliveryFee;

Console.WriteLine("\n--- CUSTOMER RECEIPT ---");
Console.WriteLine($"Subtotal: {subtotal,10:N2}");
Console.WriteLine($"Delivery: {deliveryFee,10:N2}");
Console.WriteLine($"Total:    {total,10:N2}");

// Exercise 5: Integer Division

int result1 = 7 / 2;
decimal result2 = (decimal)7 / 2;

Console.WriteLine("\n--- DIVISION ---");
Console.WriteLine($"Integer division: {result1}");
Console.WriteLine($"Decimal division: {result2}");

// For splitting delivery fees into 3 parts,
// decimal division is better because it preserves fractional amounts.

// Exercise 6: Value Types vs Reference Types

// Value type example
int originalNumber = 10;
int copiedNumber = originalNumber;

copiedNumber = 20;

Console.WriteLine("\n--- VALUE TYPES ---");
Console.WriteLine($"Original number: {originalNumber}");
Console.WriteLine($"Copied number: {copiedNumber}");

// Reference type example
List<string> originalOrders = new List<string> { "Burger", "Pizza" };
List<string> copiedOrders = originalOrders;

copiedOrders.Add("Salad");

Console.WriteLine("\n--- REFERENCE TYPES ---");
Console.WriteLine($"Original orders: {string.Join(", ", originalOrders)}");
Console.WriteLine($"Copied orders: {string.Join(", ", copiedOrders)}");

// Integers are value types, so copying creates an independent value.
// Lists are reference types, so both variables refer to the same list.

// Exercise 7: Nullable Reference Types

string? customerName = null;

// 1. Explicit null check
if (customerName != null)
{
    Console.WriteLine($"Name length: {customerName.Length}");
}
else
{
    Console.WriteLine("Customer name is null.");
}

// 2. Null-coalescing operator (??)
int nameLength = customerName?.Length ?? 0;
Console.WriteLine($"Name length using ??: {nameLength}");

// 3. Null-conditional operator (?.)
Console.WriteLine($"Name length using ?.: {customerName?.Length}");

// Exercise 8: Validate ETB Amount

Console.WriteLine("\n--- ETB PAYMENT VALIDATION ---");
Console.Write("Enter payment amount in ETB: ");

string? input = Console.ReadLine();

if (decimal.TryParse(input, out decimal amount))
{
    if (amount <= 0)
    {
        Console.WriteLine("Invalid amount. Enter a positive amount.");
    }
    else
    {
        Console.WriteLine($"Payment amount: {amount:N2} ETB");
    }
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid number.");
}