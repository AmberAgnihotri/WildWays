using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WildWays.Models;

namespace WildWays.Data
{
    public class WildWaysContext : DbContext
    {
        public WildWaysContext (DbContextOptions<WildWaysContext> options)
            : base(options)
        {
        }

        public DbSet<WildWays.Models.Dieren> Dier { get; set; } = default!;
        public DbSet<WildWays.Models.Transports> Transport { get; set; } = default!;
    }
}
