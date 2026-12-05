namespace RealEstateRental.Models;

public class Property
{
    public int Id { get; set; }
    public int OwnerId { get; set; }          // which User owns it
    public string Type { get; set; } = "";    // Apartment, House, Studio...
    public string Area { get; set; } = "";    // Beirut, Jounieh, Saida...
    public int Rooms { get; set; }
    public decimal MonthlyRent { get; set; }
    public string PhotoPath { get; set; } = "";
    public bool IsRented { get; set; }
}