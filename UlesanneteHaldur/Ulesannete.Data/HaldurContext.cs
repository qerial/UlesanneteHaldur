using Microsoft.EntityFrameworkCore;
using Ulesannete.Core.Domain;

namespace Ulesannete.Data
{
    public class HaldurContext : DbContext
    {
        public HaldurContext(DbContextOptions<HaldurContext> options) : base(options)
        {

        }
        public DbSet<Haldur> Haldurs { get; set; }
    }
}

//EntityFrameworkCore\Update-Database -Project Ulesannete.Data -StartupProject UlesanneteHaldur -Context HaldurContext
