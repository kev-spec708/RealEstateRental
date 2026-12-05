namespace RealEstateRental.Models;

public class Payment
{
    public int Id { get; set; }
    public int ContractId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string Month { get; set; } = "";   // e.g. "2026-12"
}