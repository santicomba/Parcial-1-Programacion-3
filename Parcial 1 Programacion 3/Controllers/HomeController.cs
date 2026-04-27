using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial_1_Programacion_3.Data;
using Parcial_1_Programacion_3.Models;

namespace Parcial_1_Programacion_3.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var favoritos = await _context.Productos
            .Where(p => p.Favorito)
            .ToListAsync();
        return View(favoritos);
    }
}