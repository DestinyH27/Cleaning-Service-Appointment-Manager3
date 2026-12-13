// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: Represents a residential cleaning customer.

public class Customer : IDisplayable
{
    private string name = string.Empty;
    public int CustomerId { get; set; }
    public string Name
    {
        get => name;
        set => name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Customer name is required.") : value.Trim();
    }
    public string Phone { get; set; }
    public string Address { get; set; }

    public Customer(int id, string name, string phone, string address)
    {
        CustomerId = id;
        Name = name;
        Phone = phone;
        Address = address;
    }

    public string GetDisplayText() =>
        $"Customer #{CustomerId} | {Name}\nPhone: {Phone}\nAddress: {Address}";

    public override string ToString() => GetDisplayText();
}
