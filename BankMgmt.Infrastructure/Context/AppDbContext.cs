

using BankMgmt.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace BankMgmt.Infrastructure.Context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}
        public DbSet<Bank> Bank { get; set; }
    }
}
