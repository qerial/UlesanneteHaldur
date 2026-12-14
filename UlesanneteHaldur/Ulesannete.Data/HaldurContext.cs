using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;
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
