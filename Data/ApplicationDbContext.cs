using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLyPhuongTien_CK.Models;

namespace QuanLyPhuongTien_CK.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<VehicleType> VehicleTypes { get; set; } = default!;
    public DbSet<Vehicle> Vehicles { get; set; } = default!;
}
