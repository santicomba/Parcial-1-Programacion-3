using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Parcial_1_Programacion_3.Models;

namespace Parcial_1_Programacion_3.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

public DbSet<Parcial_1_Programacion_3.Models.Productos> Productos { get; set; } = default!;
}
