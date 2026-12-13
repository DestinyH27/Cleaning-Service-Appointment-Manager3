// Name: Destiny Hull
// Date: December 12, 2026
// Assignment: SDC320 Course Project - Final Release (Phase 3)
// Description: Abstract base class for cleaning services.

public abstract class CleaningService
{
    public string ServiceType { get; protected set; }

    protected CleaningService(string type)
    {
        ServiceType = type;
    }

    public abstract string GetDescription();
    public override string ToString() => GetDescription();
}
