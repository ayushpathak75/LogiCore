namespace LogiCore.Api.Models;

public class Customer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public string? CompanyName { get; set; }
    public string? Address { get; set; }

    public string? GSTNumber { get; set; }
    public string? Email { get; set; }
    public string? Mobile { get; set; }

    // Prepaid / Credit / Cash / Walk-in
    public string CustomerType { get; set; } = "Prepaid";

    // Weekly / Monthly / OnDelivery
    public string BillingCycle { get; set; } = "OnDelivery";

    public decimal CreditLimit { get; set; }
    public decimal OutstandingAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
