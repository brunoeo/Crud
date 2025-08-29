using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CrudApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Evento> Evento { get; set; }

        public DbSet<Tipo> Tipo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Configurações adicionais se quiser
                modelBuilder.Entity<Tipo>()
                    .HasMany(t => t.Eventos)
                    .WithOne(e => e.Tipo)
                    .HasForeignKey(e => e.TipoId);
            }
    }
}