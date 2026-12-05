namespace RealEstateRental.Models;

public class VisitRequest
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int TenantId { get; set; }
    public DateTime VisitDate { get; set; }
    public VisitStatus Status { get; set; } = VisitStatus.Pending;
}