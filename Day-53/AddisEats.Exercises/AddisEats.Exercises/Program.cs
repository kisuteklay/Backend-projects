using AddisEats.Catalog;

var restaurant = new Restaurant
{
    Id = 1,
    Name = "Addis Eats",
    Area = "Bole"
};

Console.WriteLine(restaurant.DisplayName);

var customer1 = new Customer("Sara", "0912345678");
var customer2 = new Customer("Sara", "0912345678");
Console.WriteLine($"Records equal: {customer1 == customer2}");

var classCustomer1 = new CustomerClass("Sara", "0912345678");
var classCustomer2 = new CustomerClass("Sara", "0912345678");
Console.WriteLine($"Classes equal: {classCustomer1 == classCustomer2}");

var order = new Order
{
    CustomerName = "Sara",
    Area = "Bole",
    Amount = 500m,
    OrderDate = DateTime.Now
};
Console.WriteLine($"Order: {order.Amount} ETB");

IDiscountPolicy policy = new PercentageDiscount();
Console.WriteLine($"Discounted: {policy.Apply(500m)} ETB");

var validator = new AmountValidator();
validator.ValidateAmount(500m);