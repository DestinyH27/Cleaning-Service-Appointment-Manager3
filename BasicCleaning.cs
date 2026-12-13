// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: Routine residential cleaning, including dusting, vacuuming and surface cleaning.

public class BasicCleaning : CleaningService
{
    public BasicCleaning() : base("Basic") { }

    public override string GetDescription() => "Routine residential cleaning, including dusting, vacuuming and surface cleaning.";
    public override string ToString() => ServiceType + " Cleaning";
}
