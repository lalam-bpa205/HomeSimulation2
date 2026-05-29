using HomeSimulation2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation2.DAL.Context
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext>opt):base(opt) 
        {
        }
        public DbSet<Place> Places {  get; set; }
        public DbSet<City> Cities {  get; set; }
    }
}
