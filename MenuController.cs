// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: Handles console input, validation and display of records.

public class MenuController
{
    private readonly DatabaseManager repository = new();

    public void Run()
    {
        repository.InitializeDatabase();
        while (true)
        {
            ShowMenu();
            try
            {
                switch (ReadInput("Choose an option: "))
                {
                    case "1": AddCustomer(); break;
                    case "2": PrintRecords(repository.GetCustomers()); break;
                    case "3": ScheduleAppointment(); break;
                    case "4": PrintRecords(repository.GetAppointments()); break;
                    case "5": UpdateAppointment(); break;
                    case "6": repository.CancelAppointment(ReadId("Appointment ID: "));
                        Console.WriteLine("Appointment cancelled."); break;
                    case "7": Console.WriteLine("Goodbye!"); return;
                    case "8": UpdateCustomer(); break;
                    case "9": repository.DeleteCustomer(ReadId("Customer ID: "));
                        Console.WriteLine("Customer deleted."); break;
                    default: Console.WriteLine("Please choose a valid menu option."); break;
                }
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex) { Console.WriteLine("Database error: " + ex.Message); }
            catch (EndOfStreamException) { return; }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
            catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("\nCleaning Service Appointment Manager");
        Console.WriteLine("1. Add customer\n2. View customers\n3. Schedule appointment");
        Console.WriteLine("4. View appointments\n5. Update appointment\n6. Cancel appointment");
        Console.WriteLine("7. Exit\n8. Update customer\n9. Delete customer");
    }

    private static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private static int ReadId(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadInput(prompt), out int id) && id > 0) return id;
            Console.WriteLine("Enter a positive integer ID.");
        }
    }

    private static string ReadName()
    {
        while (true)
        {
            string name = ReadInput("Customer name: ");
            if (!string.IsNullOrWhiteSpace(name)) return name;
            Console.WriteLine("Name is required.");
        }
    }

    private static DateTime ReadDate()
    {
        while (true)
        {
            if (DateTime.TryParse(ReadInput("Appointment date and time (yyyy-MM-dd HH:mm): "), out DateTime date)) return date;
            Console.WriteLine("Enter a valid date and time.");
        }
    }

    private static decimal ReadPrice()
    {
        while (true)
        {
            if (decimal.TryParse(ReadInput("Estimated price: $"), out decimal price) && price >= 0) return price;
            Console.WriteLine("Enter a nonnegative price.");
        }
    }

    private static CleaningService ReadService()
    {
        while (true)
        {
            switch (ReadInput("Service (1. Basic / 2. Deep): "))
            {
                case "1": return new BasicCleaning();
                case "2": return new DeepCleaning();
                default: Console.WriteLine("Choose 1 or 2."); break;
            }
        }
    }

    private static string ReadStatus()
    {
        while (true)
        {
            switch (ReadInput("Status (1. Scheduled / 2. Completed / 3. Cancelled): "))
            {
                case "1": return "Scheduled";
                case "2": return "Completed";
                case "3": return "Cancelled";
                default: Console.WriteLine("Choose 1, 2 or 3."); break;
            }
        }
    }

    private int ReadCustomerId()
    {
        int id = ReadId("Customer ID: ");
        if (repository.GetCustomer(id) == null) throw new ArgumentException("Customer not found.");
        return id;
    }

    private void AddCustomer()
    {
        var customer = repository.AddCustomer(ReadName(), ReadInput("Phone: "), ReadInput("Address: "));
        Console.WriteLine("Customer added.\n" + customer.GetDisplayText());
    }

    private void UpdateCustomer()
    {
        int id = ReadCustomerId();
        repository.UpdateCustomer(id, ReadName(), ReadInput("Phone: "), ReadInput("Address: "));
        Console.WriteLine("Customer updated.");
    }

    private void ScheduleAppointment()
    {
        if (repository.GetCustomers().Count == 0) { Console.WriteLine("Add a customer first."); return; }
        PrintRecords(repository.GetCustomers());
        var appointment = repository.AddAppointment(ReadCustomerId(), ReadService(), ReadDate(), ReadPrice());
        Console.WriteLine("Appointment scheduled.\n" + appointment.GetDisplayText());
    }

    private void UpdateAppointment()
    {
        int id = ReadId("Appointment ID: ");
        var appointment = repository.GetAppointment(id) ?? throw new ArgumentException("Appointment not found.");
        Console.WriteLine(appointment.GetDisplayText());
        PrintRecords(repository.GetCustomers());
        repository.UpdateAppointment(id, ReadCustomerId(), ReadService(), ReadDate(), ReadPrice(), ReadStatus());
        Console.WriteLine("Appointment updated.\n" + repository.GetAppointment(id)!.GetDisplayText());
    }

    private static void PrintRecords(IEnumerable<IDisplayable> records)
    {
        bool found = false;
        foreach (var record in records)
        {
            found = true;
            Console.WriteLine(record.GetDisplayText() + "\n");
        }
        if (!found) Console.WriteLine("No records found.");
    }
}
