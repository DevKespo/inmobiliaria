using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InmobiliariaWeb.Data;
using InmobiliariaWeb.Models;

namespace InmobiliariaWeb.Controllers
{
    public class InmueblesController : Controller
    {
        private readonly InmobiliariaDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public InmueblesController(InmobiliariaDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Inmuebles
        public async Task<IActionResult> Index(string direccion, string localidad, string operacion, string disponible, string codigo)
        {
            var query = _context.Inmuebles
                .Include(i => i.Imagenes)
                .Include(i => i.Detalles).ThenInclude(d => d.Cliente)
                .AsQueryable();

            if (!string.IsNullOrEmpty(codigo))
            {
                query = query.Where(i => i.Codigo.Contains(codigo));
            }

            if (!string.IsNullOrEmpty(direccion))
            {
                query = query.Where(i => i.Direccion.Contains(direccion));
            }
            if (!string.IsNullOrEmpty(localidad))
            {
                query = query.Where(i => i.Localidad.Contains(localidad));
            }
            if (!string.IsNullOrEmpty(operacion))
            {
                query = query.Where(i => i.Operacion == operacion);
            }
            if (!string.IsNullOrEmpty(disponible))
            {
                bool isDisponible = disponible == "true";
                query = query.Where(i => i.Disponible == isDisponible);
            }

            return View(await query.ToListAsync());
        }

        // GET: Inmuebles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Inmuebles == null)
            {
                return NotFound();
            }

            var inmueble = await _context.Inmuebles
                .Include(i => i.Imagenes)
                .Include(i => i.Detalles).ThenInclude(d => d.Cliente)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inmueble == null)
            {
                return NotFound();
            }

            return View(inmueble);
        }

        // GET: Inmuebles/Create
        public IActionResult Create()
        {
            ViewBag.Clientes = new MultiSelectList(_context.Clientes, "Id", "Nombre");
            ViewBag.Inquilinos = new SelectList(_context.Clientes, "Id", "Nombre");
            return View();
        }

        // POST: Inmuebles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Tipo,Direccion,Localidad,Precio,Moneda,Operacion,Disponible,Observaciones,FechaAlta")] Inmueble inmueble, List<IFormFile> archivos, int[] clientesIds, int? inquilinoId)
        {
            if (ModelState.IsValid)
            {
                // Generate unique code
                var lastInmueble = await _context.Inmuebles
                    .OrderByDescending(i => i.Id)
                    .FirstOrDefaultAsync();
                
                int nextNumber = 1;
                if (lastInmueble != null && !string.IsNullOrEmpty(lastInmueble.Codigo))
                {
                    // Extract number from last code (format: INM-XXXX)
                    var lastCode = lastInmueble.Codigo.Replace("INM-", "");
                    if (int.TryParse(lastCode, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }
                
                inmueble.Codigo = $"INM-{nextNumber:D4}";
                
                if (inquilinoId.HasValue)
                {
                    inmueble.Disponible = false; // Auto-set not available if occupied
                }

                if (clientesIds != null || inquilinoId.HasValue)
                {
                    inmueble.Detalles = new List<InmuebleCliente>();
                    
                    if (clientesIds != null)
                    {
                        foreach (var id in clientesIds)
                        {
                              inmueble.Detalles.Add(new InmuebleCliente 
                              { 
                                  ClienteId = id, 
                                  Rol = "Propietario" 
                              });
                        }
                    }

                    if (inquilinoId.HasValue)
                    {
                        inmueble.Detalles.Add(new InmuebleCliente
                        {
                            ClienteId = inquilinoId.Value,
                            Rol = "Inquilino"
                        });
                    }
                }

                _context.Add(inmueble);
                await _context.SaveChangesAsync();

                // Save Images
                if (archivos != null && archivos.Count > 0)
                {
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/inmuebles", inmueble.Id.ToString());
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    foreach (var archivo in archivos)
                    {
                        if (archivo.Length > 0 && archivo.Length <= 5242880) // 5MB Limit
                        {
                            var guid = Guid.NewGuid().ToString();
                            var extension = Path.GetExtension(archivo.FileName);
                            if (new[] { ".jpg", ".jpeg", ".png" }.Contains(extension.ToLower()))
                            {
                                var fileName = guid + extension;
                                var filePath = Path.Combine(path, fileName);
                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    await archivo.CopyToAsync(stream);
                                }

                                var imagen = new ImagenInmueble
                                {
                                    InmuebleId = inmueble.Id,
                                    Ruta = $"/uploads/inmuebles/{inmueble.Id}/{fileName}"
                                };
                                _context.ImagenesInmueble.Add(imagen);
                            }
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            return View(inmueble);
        }

        // GET: Inmuebles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Inmuebles == null)
            {
                return NotFound();
            }

            var inmueble = await _context.Inmuebles
                .Include(i => i.Detalles)
                .Include(i => i.Imagenes)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (inmueble == null)
            {
                return NotFound();
            }

            ViewBag.Clientes = new MultiSelectList(_context.Clientes, "Id", "Nombre", inmueble.Detalles.Where(d => d.Rol == "Propietario").Select(d => d.ClienteId));
            
            var inquilinoActual = inmueble.Detalles.FirstOrDefault(d => d.Rol == "Inquilino");
            ViewBag.Inquilinos = new SelectList(_context.Clientes, "Id", "Nombre", inquilinoActual?.ClienteId);

            return View(inmueble);
        }

        // POST: Inmuebles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Tipo,Direccion,Localidad,Precio,Moneda,Operacion,Disponible,Observaciones,FechaAlta")] Inmueble inmueble, List<IFormFile> archivos, int[] clientesIds, int? inquilinoId)
        {
            if (id != inmueble.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Load original to update relationships
                    var inmuebleDb = await _context.Inmuebles.Include(i => i.Detalles).FirstOrDefaultAsync(i => i.Id == id);
                    if (inmuebleDb == null) return NotFound();

                    // Update scalar properties
                    _context.Entry(inmuebleDb).CurrentValues.SetValues(inmueble);
                    
                    if (inquilinoId.HasValue)
                    {
                        inmuebleDb.Disponible = false; // Auto-update
                    }

                    // Update Clientes (via InmuebleCliente)
                     if (inmuebleDb.Detalles == null) inmuebleDb.Detalles = new List<InmuebleCliente>();
                     inmuebleDb.Detalles.Clear();
                     
                     if (clientesIds != null)
                     {
                        foreach (var cId in clientesIds)
                        {
                            inmuebleDb.Detalles.Add(new InmuebleCliente 
                            { 
                                ClienteId = cId, 
                                Rol = "Propietario" 
                            });
                        }
                     }

                     if (inquilinoId.HasValue)
                     {
                        inmuebleDb.Detalles.Add(new InmuebleCliente
                        {
                            ClienteId = inquilinoId.Value,
                            Rol = "Inquilino"
                        });
                     }

                    await _context.SaveChangesAsync();

                    // Save Images (Same logic as Create)
                    if (archivos != null && archivos.Count > 0)
                    {
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/inmuebles", inmueble.Id.ToString());
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        foreach (var archivo in archivos)
                        {
                            if (archivo.Length > 0 && archivo.Length <= 5242880) // 5MB Limit
                            {
                                var guid = Guid.NewGuid().ToString();
                                var extension = Path.GetExtension(archivo.FileName);
                                if (new[] { ".jpg", ".jpeg", ".png" }.Contains(extension.ToLower()))
                                {
                                    var fileName = guid + extension;
                                    var filePath = Path.Combine(path, fileName);
                                    using (var stream = new FileStream(filePath, FileMode.Create))
                                    {
                                        await archivo.CopyToAsync(stream);
                                    }

                                    var imagen = new ImagenInmueble
                                    {
                                        InmuebleId = inmueble.Id,
                                        Ruta = $"/uploads/inmuebles/{inmueble.Id}/{fileName}"
                                    };
                                    _context.ImagenesInmueble.Add(imagen);
                                }
                            }
                        }
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InmuebleExists(inmueble.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(inmueble);
        }

        // GET: Inmuebles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Inmuebles == null)
            {
                return NotFound();
            }

            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inmueble == null)
            {
                return NotFound();
            }

            return View(inmueble);
        }

        // POST: Inmuebles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Inmuebles == null)
            {
                return Problem("Entity set 'InmobiliariaDbContext.Inmuebles'  is null.");
            }
            var inmueble = await _context.Inmuebles.FindAsync(id);
            if (inmueble != null)
            {
                _context.Inmuebles.Remove(inmueble);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("DeleteImage")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImageConfirmed(int id)
        {
             if (_context.ImagenesInmueble == null)
            {
                return Problem("Entity set 'InmobiliariaDbContext.ImagenesInmueble'  is null.");
            }
            var imagen = await _context.ImagenesInmueble.FindAsync(id);
            if (imagen != null)
            {
                // Delete file from server
                var imagePath = Path.Combine(_hostEnvironment.WebRootPath, imagen.Ruta.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }

                _context.ImagenesInmueble.Remove(imagen);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Edit), new { id = imagen.InmuebleId });
            }
            return NotFound();
        }

        private bool InmuebleExists(int id)
        {
          return (_context.Inmuebles?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
