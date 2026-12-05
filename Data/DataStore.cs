using RealEstateRental.Models;

namespace RealEstateRental.Data;

// Holds all the app's data in memory (Phase 1).
// "static" = one shared copy that every form can use.
public static class DataStore
{
    public static List<User> Users { get; } = new();
    public static List<Property> Properties { get; } = new();
    public static List<VisitRequest> VisitRequests { get; } = new();
    public static List<Contract> Contracts { get; } = new();
    public static List<Payment> Payments { get; } = new();

    // The currently logged-in user (set by the Login form)
    public static User? CurrentUser { get; set; }

    // Runs once, the first time DataStore is used
    static DataStore()
    {
        SeedData();
    }

    private static void SeedData()
    {
        // ----- Users -----
        Users.Add(new User { Id = 1, Username = "admin", Password = "admin123", FullName = "System Admin", Phone = "70000000", Role = UserRole.Admin });
        Users.Add(new User { Id = 2, Username = "owner1", Password = "1234", FullName = "Georges Haddad", Phone = "71111111", Role = UserRole.Owner });
        Users.Add(new User { Id = 3, Username = "owner2", Password = "1234", FullName = "Rana Khoury", Phone = "71222222", Role = UserRole.Owner });
        Users.Add(new User { Id = 4, Username = "tenant1", Password = "1234", FullName = "Ali Hassan", Phone = "76333333", Role = UserRole.Tenant });
        Users.Add(new User { Id = 5, Username = "tenant2", Password = "1234", FullName = "Maya Saad", Phone = "76444444", Role = UserRole.Tenant });

        // ----- Properties -----
        Properties.Add(new Property { Id = 1, OwnerId = 2, Type = "Apartment", Area = "Beirut", Rooms = 3, MonthlyRent = 800 });
        Properties.Add(new Property { Id = 2, OwnerId = 2, Type = "Studio", Area = "Beirut", Rooms = 1, MonthlyRent = 450 });
        Properties.Add(new Property { Id = 3, OwnerId = 3, Type = "House", Area = "Jounieh", Rooms = 4, MonthlyRent = 1200 });
        Properties.Add(new Property { Id = 4, OwnerId = 3, Type = "Apartment", Area = "Saida", Rooms = 2, MonthlyRent = 500, IsRented = true });
        Properties.Add(new Property { Id = 5, OwnerId = 2, Type = "Apartment", Area = "Tripoli", Rooms = 3, MonthlyRent = 400 });

        // ----- A visit request -----
        VisitRequests.Add(new VisitRequest { Id = 1, PropertyId = 1, TenantId = 4, VisitDate = DateTime.Today.AddDays(2), Status = VisitStatus.Pending });

        // ----- A contract (property 4 is rented by tenant2) -----
        Contracts.Add(new Contract { Id = 1, PropertyId = 4, TenantId = 5, StartDate = new DateTime(2026, 11, 1), EndDate = new DateTime(2027, 10, 31), MonthlyRent = 500 });

        // ----- A payment for that contract -----
        Payments.Add(new Payment { Id = 1, ContractId = 1, PaymentDate = new DateTime(2026, 11, 1), Amount = 500, Month = "2026-11" });
    }

    // Gives the next free Id for a list (uses LINQ Max)
    public static int NextId<T>(List<T> list, Func<T, int> getId)
    {
        return list.Count == 0 ? 1 : list.Max(getId) + 1;
    }
}