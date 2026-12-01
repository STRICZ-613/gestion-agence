namespace TravelAgency.Shared.Constants;

public static class AppConstants
{
    public const int DefaultPort = 5000;
    public const string DefaultServerAddress = "localhost:5000";

    // Sequential numbers: PREFIX-YEAR-0001
    public const string BookingPrefix = "RES";
    public const string InvoicePrefix = "FAC";
    public const string ReceiptPrefix = "REC";

    public const string DefaultAdminUsername = "admin";
    // Default password for the seeded admin: CHANGE IT after the first login.
    public const string DefaultAdminPassword = "admin123";
}
