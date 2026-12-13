// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: Entry point for the console application.

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Cleaning Service Appointment Manager | Destiny Hull");
        try { new MenuController().Run(); }
        catch (Microsoft.Data.Sqlite.SqliteException ex)
        {
            Console.WriteLine("Database error: " + ex.Message);
        }
    }
}
