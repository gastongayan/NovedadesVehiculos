using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovedadesVehiculos.Data;
using NovedadesVehiculos.Models;
using Rotativa.AspNetCore;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovedadesVehiculos.Data;
using NovedadesVehiculos.Models;
using Rotativa.AspNetCore;

public class RegistrosNovedadesController : Controller
{
    private readonly ApplicationDbContext _context;

    public RegistrosNovedadesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =====================================
    // INDEX
    // =====================================
    public async Task<IActionResult> Index(string patente, DateTime? fecha)
    {
        var query = _context.RegistrosNovedades
            .Include(r => r.Vehiculo)
            .Include(r => r.Chofer)
            .AsQueryable();

        if (!string.IsNullOrEmpty(patente))
            query = query.Where(r => r.Vehiculo.Patente.Contains(patente));

        if (fecha.HasValue)
            query = query.Where(r => r.FechaHoraCargo.Date == fecha.Value.Date);

        var registros = await query
            .OrderByDescending(r => r.FechaHoraCargo)
            .ToListAsync();

        ViewBag.Patente = patente;
        ViewBag.Fecha = fecha;

        return View(registros);
    }

    // =====================================
    // DETAILS
    // =====================================
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var registro = await _context.RegistrosNovedades
            .Include(r => r.Vehiculo)
            .Include(r => r.Chofer)
            .Include(r => r.Comisiones)
                .ThenInclude(c => c.CargasCombustible)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (registro == null) return NotFound();

        return View(registro);
    }

    // =====================================
    // CREATE (GET)
    // =====================================
    public IActionResult Create()
    {
        ViewBag.Choferes = _context.Choferes.ToList();
        ViewBag.Vehiculos = _context.Vehiculos.ToList();

        // 🔥 IMPORTANTE: nunca enviar null
        return View(new RegistroNovedad());
    }

    // =====================================
    // CREATE (POST)
    // =====================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegistroNovedad model)
    {
        model.ElementosVehiculo ??= new List<string>();

        if (!Enum.IsDefined(typeof(NivelFluido), model.Aceite))
            ModelState.AddModelError("Aceite", "Debe seleccionar nivel de aceite.");

        if (!Enum.IsDefined(typeof(NivelFluido), model.Refrigerante))
            ModelState.AddModelError("Refrigerante", "Debe seleccionar nivel de refrigerante.");

        if (!Enum.IsDefined(typeof(NivelFluido), model.LiquidoHidraulico))
            ModelState.AddModelError("LiquidoHidraulico", "Debe seleccionar nivel hidráulico.");

        if (ModelState.IsValid)
        {
            model.FechaHoraCargo = DateTime.Now;

            _context.RegistrosNovedades.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Choferes = await _context.Choferes.ToListAsync();
        ViewBag.Vehiculos = await _context.Vehiculos.ToListAsync();

        return View(model);
    }

    // =====================================
    // COMPLETAR (GET)
    // =====================================
    public async Task<IActionResult> Completar(int? id)
    {
        if (id == null) return NotFound();

        var registro = await _context.RegistrosNovedades
            .Include(r => r.Vehiculo)
            .Include(r => r.Chofer)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (registro == null || registro.Completado)
        {
            TempData["Error"] = "Registro no encontrado o ya completado.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(registro);
    }

    // =====================================
    // COMPLETAR (POST)
    // =====================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Completar(int id, RegistroNovedad modelo)
    {
        var registro = await _context.RegistrosNovedades.FindAsync(id);

        if (registro == null || registro.Completado)
        {
            TempData["Error"] = "No se puede completar.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!modelo.KilometrajeFinal.HasValue || !modelo.CombustibleFinal.HasValue)
        {
            ModelState.AddModelError("", "Debe ingresar kilometraje y combustible final.");
        }
        else if (modelo.KilometrajeFinal < registro.KilometrajeInicial)
        {
            ModelState.AddModelError("KilometrajeFinal", "No puede ser menor al inicial.");
        }

        if (ModelState.IsValid)
        {
            registro.KilometrajeFinal = modelo.KilometrajeFinal;
            registro.CombustibleFinal = modelo.CombustibleFinal;
            registro.FechaHoraRetorno = DateTime.Now;
            registro.Completado = true;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(registro);
    }

    // =====================================
    // EXPORT PDF
    // =====================================
    public async Task<IActionResult> ExportPdf(int? id)
    {
        if (id == null) return NotFound();

        var registro = await _context.RegistrosNovedades
            .Include(r => r.Vehiculo)
            .Include(r => r.Chofer)
            .Include(r => r.Comisiones)
                .ThenInclude(c => c.CargasCombustible)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (registro == null) return NotFound();

        return new ViewAsPdf("DetailsPdf", registro)
        {
            FileName = $"Novedades_{registro.Vehiculo?.Patente ?? "SinPatente"}_{registro.FechaHoraCargo:yyyyMMdd_HHmm}.pdf",
            PageSize = Rotativa.AspNetCore.Options.Size.A4,
            PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
            PageMargins = new Rotativa.AspNetCore.Options.Margins(10, 10, 10, 10)
        };
    }
}

