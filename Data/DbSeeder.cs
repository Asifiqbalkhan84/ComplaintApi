using ComplaintApi.Models;

namespace ComplaintApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;
        db.Users.AddRange(
            new AppUser { Username = "admin", FullName = "System Admin", Role = Roles.Admin, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), CreatedDate = DateTime.Now.ToShortTimeString() },
            new AppUser { Username = "asifiqbal@gmail.com", FullName = "Asif Khan", Role = Roles.User, PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"), CreatedDate = DateTime.Now.ToShortTimeString() },
            new AppUser { Username = "sam@gmail.com", FullName = "Sk Sameer", Role = Roles.User, PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123") , CreatedDate = DateTime.Now.ToShortTimeString() });
        db.SaveChanges();
    }
}
