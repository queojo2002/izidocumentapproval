namespace IZI.DA.Domain.Core.Entities;

public class TrialRegistrations
{
    public Guid Id { get; set; }
    public string Product { get; set; } = null!;
    public byte BusinessType { get; set; } // 0 = Doanh nghiệp, 1 = HKD
    public string? CCCD { get; set; }
    public string? TaxCode { get; set; }
    public string? TenantName { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? JobPosition { get; set; }
    public string? SalerCode { get; set; }
    public byte Status { get; set; } // 0 = Pending, 1 = Approved, 2 = Rejected
    public DateTimeOffset CreatedAt { get; set; }
}

