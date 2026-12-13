// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: Detailed residential cleaning, including baseboards and thorough surface cleaning.

public class DeepCleaning : CleaningService
{
    public DeepCleaning() : base("Deep") { }

    public override string GetDescription() => "Detailed residential cleaning, including baseboards and thorough surface cleaning.";
    public override string ToString() => ServiceType + " Cleaning";
}
