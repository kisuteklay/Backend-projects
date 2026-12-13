record Customer(string Name, string Phone);

class CustomerClass
{
    public string Name { get; set; }
    public string Phone { get; set; }

    public CustomerClass(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }
}

class Program
{
    static void Main()
    {
        // Record comparison
        var customer1 = new Customer("Sara", "0912345678");
        var customer2 = new Customer("Sara", "0912345678");

        Console.WriteLine("Record comparison:");
        Console.WriteLine(customer1 == customer2);

        // Class comparison
        var classCustomer1 = new CustomerClass("Sara", "0912345678");
        var classCustomer2 = new CustomerClass("Sara", "0912345678");

        Console.WriteLine("Class comparison:");
        Console.WriteLine(classCustomer1 == classCustomer2);
    }
}
