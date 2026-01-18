using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ConfiguratorAuto.Models;

namespace ConfiguratorAuto.Data
{
    public class ConfiguratorAutoContext : DbContext
    {
        public ConfiguratorAutoContext (DbContextOptions<ConfiguratorAutoContext> options)
            : base(options)
        {
        }

        public DbSet<ConfiguratorAuto.Models.Marca> Marca { get; set; } = default!;
        public DbSet<ConfiguratorAuto.Models.Client> Client { get; set; } = default!;
        public DbSet<ConfiguratorAuto.Models.Dotare> Dotare { get; set; } = default!;
        public DbSet<ConfiguratorAuto.Models.Masina> Masina { get; set; } = default!;
        public DbSet<ConfiguratorAuto.Models.MasinaDotare> MasinaDotare { get; set; }
    }
}
