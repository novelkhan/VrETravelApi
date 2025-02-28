using ETravelApi.Models.Customer;
using ETravelApi.Models.Package;
using ETravelApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<CustomerData> CustomerData { get; set; }
    public DbSet<CustomerFile> CustomerFiles { get; set; }
    public DbSet<CartItem> CartItem { get; set; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<PackageData> PackageData { get; set; }
    public DbSet<PackageImage> PackageImages { get; set; }
}