// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: SQLite persistence for customers and appointments.

using Microsoft.Data.Sqlite;
using System.Globalization;

public class DatabaseManager
{
    private readonly string connectionString = "Data Source=cleaning_manager.db;Foreign Keys=True";

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }

    private static SqliteCommand Command(SqliteConnection connection, string sql,
        params (string Name, object Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var parameter in parameters)
            command.Parameters.AddWithValue(parameter.Name, parameter.Value);
        return command;
    }

    public void InitializeDatabase()
    {
        using var connection = OpenConnection();
        using var command = Command(connection, """
            PRAGMA foreign_keys = ON;
            CREATE TABLE IF NOT EXISTS Customers (
                CustomerId INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL CHECK(length(trim(Name)) > 0),
                Phone TEXT, Address TEXT
            );
            CREATE TABLE IF NOT EXISTS Appointments (
                AppointmentId INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerId INTEGER NOT NULL REFERENCES Customers(CustomerId) ON DELETE RESTRICT,
                ServiceType TEXT NOT NULL CHECK(ServiceType IN ('Basic', 'Deep')),
                AppointmentDate TEXT NOT NULL,
                EstimatedPriceCents INTEGER NOT NULL CHECK(EstimatedPriceCents >= 0),
                Status TEXT NOT NULL CHECK(Status IN ('Scheduled', 'Completed', 'Cancelled'))
            );
            """);
        command.ExecuteNonQuery();
        Console.WriteLine("SQLite database ready (cleaning_manager.db).");
    }

    private static int InsertId(SqliteConnection connection, SqliteCommand command)
    {
        command.ExecuteNonQuery();
        using var query = Command(connection, "SELECT last_insert_rowid();");
        return checked((int)(long)query.ExecuteScalar()!);
    }

    private static Customer ReadCustomer(SqliteDataReader reader, int offset = 0) =>
        new(reader.GetInt32(offset), reader.GetString(offset + 1),
            reader.IsDBNull(offset + 2) ? "" : reader.GetString(offset + 2),
            reader.IsDBNull(offset + 3) ? "" : reader.GetString(offset + 3));

    public Customer AddCustomer(string name, string phone, string address)
    {
        var customer = new Customer(0, name, phone, address);
        using var connection = OpenConnection();
        using var command = Command(connection,
            "INSERT INTO Customers (Name, Phone, Address) VALUES ($name, $phone, $address)",
            ("$name", customer.Name), ("$phone", phone), ("$address", address));
        customer.CustomerId = InsertId(connection, command);
        return customer;
    }

    public Customer? GetCustomer(int id)
    {
        using var connection = OpenConnection();
        using var command = Command(connection, "SELECT CustomerId, Name, Phone, Address FROM Customers WHERE CustomerId = $id", ("$id", id));
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadCustomer(reader) : null;
    }

    public IReadOnlyList<Customer> GetCustomers()
    {
        using var connection = OpenConnection();
        using var command = Command(connection, "SELECT CustomerId, Name, Phone, Address FROM Customers ORDER BY CustomerId");
        using var reader = command.ExecuteReader();
        var customers = new List<Customer>();
        while (reader.Read()) customers.Add(ReadCustomer(reader));
        return customers;
    }

    public void UpdateCustomer(int id, string name, string phone, string address)
    {
        var customer = new Customer(id, name, phone, address);
        using var connection = OpenConnection();
        using var command = Command(connection,
            "UPDATE Customers SET Name=$name, Phone=$phone, Address=$address WHERE CustomerId=$id",
            ("$name", customer.Name), ("$phone", phone), ("$address", address), ("$id", id));
        if (command.ExecuteNonQuery() == 0) throw new ArgumentException("Customer not found.");
    }

    public void DeleteCustomer(int id)
    {
        using var connection = OpenConnection();
        using var command = Command(connection, "DELETE FROM Customers WHERE CustomerId=$id", ("$id", id));
        try
        {
            if (command.ExecuteNonQuery() == 0) throw new ArgumentException("Customer not found.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException("Cannot delete a customer with appointment history.", ex);
        }
    }

    private const string AppointmentQuery = """
        SELECT a.AppointmentId, a.ServiceType, a.AppointmentDate, a.EstimatedPriceCents,
               a.Status, c.CustomerId, c.Name, c.Phone, c.Address
        FROM Appointments a JOIN Customers c ON a.CustomerId = c.CustomerId
        """;

    private static Appointment ReadAppointment(SqliteDataReader reader)
    {
        CleaningService service = reader.GetString(1) switch
        {
            "Basic" => new BasicCleaning(),
            "Deep" => new DeepCleaning(),
            _ => throw new InvalidOperationException("Unknown cleaning service.")
        };
        return new Appointment(reader.GetInt32(0), ReadCustomer(reader, 5), service,
            DateTime.ParseExact(reader.GetString(2), "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            reader.GetInt64(3) / 100m, reader.GetString(4));
    }

    private static long ToCents(decimal price)
    {
        if (price < 0 || price > long.MaxValue / 100m || decimal.Round(price, 2) != price)
            throw new ArgumentException("Enter a nonnegative price with at most two decimal places.");
        return (long)(price * 100m);
    }

    public Appointment AddAppointment(int customerId, CleaningService service, DateTime date, decimal price)
    {
        var customer = GetCustomer(customerId) ?? throw new ArgumentException("Customer not found.");
        var appointment = new Appointment(0, customer, service, date, price);
        using var connection = OpenConnection();
        using var command = Command(connection, """
            INSERT INTO Appointments (CustomerId, ServiceType, AppointmentDate, EstimatedPriceCents, Status)
            VALUES ($customer, $service, $date, $price, $status)
            """, ("$customer", customerId), ("$service", service.ServiceType),
            ("$date", date.ToString("O", CultureInfo.InvariantCulture)), ("$price", ToCents(price)), ("$status", appointment.Status));
        appointment.AppointmentId = InsertId(connection, command);
        return appointment;
    }

    public Appointment? GetAppointment(int id)
    {
        using var connection = OpenConnection();
        using var command = Command(connection, AppointmentQuery + " WHERE a.AppointmentId=$id", ("$id", id));
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadAppointment(reader) : null;
    }

    public IReadOnlyList<Appointment> GetAppointments()
    {
        using var connection = OpenConnection();
        using var command = Command(connection, AppointmentQuery + " ORDER BY a.AppointmentId");
        using var reader = command.ExecuteReader();
        var appointments = new List<Appointment>();
        while (reader.Read()) appointments.Add(ReadAppointment(reader));
        return appointments;
    }

    public void UpdateAppointment(int id, int customerId, CleaningService service, DateTime date, decimal price, string status)
    {
        var customer = GetCustomer(customerId) ?? throw new ArgumentException("Customer not found.");
        var updated = new Appointment(id, customer, service, date, price, status);
        using var connection = OpenConnection();
        using var command = Command(connection, """
            UPDATE Appointments SET CustomerId=$customer, ServiceType=$service,
                AppointmentDate=$date, EstimatedPriceCents=$price, Status=$status WHERE AppointmentId=$id
            """, ("$customer", customerId), ("$service", service.ServiceType),
            ("$date", date.ToString("O", CultureInfo.InvariantCulture)), ("$price", ToCents(price)),
            ("$status", updated.Status), ("$id", id));
        if (command.ExecuteNonQuery() == 0) throw new ArgumentException("Appointment not found.");
    }

    public void CancelAppointment(int id)
    {
        using var connection = OpenConnection();
        using var command = Command(connection, "UPDATE Appointments SET Status='Cancelled' WHERE AppointmentId=$id", ("$id", id));
        if (command.ExecuteNonQuery() == 0) throw new ArgumentException("Appointment not found.");
    }
}
