public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public Address Address { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}

public class Address
{
    public int Id { get; set; }
    public string City { get; set; } = "";
}

public class Order
{
    public int Id { get; set; }
    public decimal Total { get; set; }
}

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}