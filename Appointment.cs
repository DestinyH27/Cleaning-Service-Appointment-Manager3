// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: Combines a customer and cleaning service with booking information.

using System.Globalization;

public class Appointment : IDisplayable
{
    private decimal estimatedPrice;
    private string status = "Scheduled";
    public int AppointmentId { get; set; }
    public Customer Customer { get; set; }
    public CleaningService Service { get; set; }
    public DateTime Date { get; set; }
    public decimal EstimatedPrice
    {
        get => estimatedPrice;
        set => estimatedPrice = value < 0 ? throw new ArgumentOutOfRangeException(nameof(value)) : value;
    }
    public string Status
    {
        get => status;
        set => status = value is "Scheduled" or "Completed" or "Cancelled"
            ? value : throw new ArgumentException("Invalid appointment status.");
    }

    public Appointment(int id, Customer customer, CleaningService service,
        DateTime date, decimal price, string status = "Scheduled")
    {
        AppointmentId = id;
        Customer = customer;
        Service = service;
        Date = date;
        EstimatedPrice = price;
        Status = status;
    }

    public string GetDisplayText() =>
        $"Appointment #{AppointmentId} | {Customer.Name} | {Service}\n" +
        $"Date: {Date:yyyy-MM-dd hh:mm tt} | Estimated Price: {EstimatedPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US"))}\n" +
        $"Status: {Status}\nService: {Service.GetDescription()}";

    public override string ToString() => GetDisplayText();
}
