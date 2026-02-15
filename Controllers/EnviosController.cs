using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiDemo.Models;

namespace ApiDemo.Controllers
{
    // [Route("api/[controller]")]: Define la ruta base de la API
    // En este caso será: https://localhost:xxxx/api/envios
    [Route("api/[controller]")]
    
    // [ApiController]: Le dice a .NET que esta clase es un controlador de API
    [ApiController]
    public class EnviosController : ControllerBase
    {
        // _context: Variable privada que contiene la conexión a la BD
        private readonly ApiDemoContext _context;

        // Constructor: Se ejecuta cuando se crea una instancia del controlador
        // ApiDemoContext context: Inyección de dependencias (automático en .NET)
        public EnviosController(ApiDemoContext context)
        {
            _context = context;
        }

        // ============================================
        // GET: api/envios
        // Obtener TODOS los envíos
        // ============================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Envio>>> GetEnvios()
        {
            // _context.Envios.ToListAsync(): Consulta todos los registros de la tabla Envios
            // async/await: Operación asíncrona (no bloquea el servidor)
            return await _context.Envios.ToListAsync();
        }

        // ============================================
        // GET: api/envios/5
        // Obtener UN envío por ID
        // ============================================
        [HttpGet("{id}")]
        public async Task<ActionResult<Envio>> GetEnvio(int id)
        {
            // FindAsync(id): Busca un registro por su clave primaria (Id)
            var envio = await _context.Envios.FindAsync(id);

            // Si no existe, retorna 404 Not Found
            if (envio == null)
            {
                return NotFound();
            }

            return envio;
        }

        // ============================================
        // POST: api/envios
        // Crear un NUEVO envío
        // ============================================
        [HttpPost]
        public async Task<ActionResult<Envio>> PostEnvio(Envio envio)
        {
            // Add: Agrega el nuevo envío al contexto
            _context.Envios.Add(envio);
            
            // SaveChangesAsync: Guarda los cambios en la base de datos
            await _context.SaveChangesAsync();

            // CreatedAtAction: Retorna 201 Created con la ubicación del recurso creado
            return CreatedAtAction(nameof(GetEnvio), new { id = envio.Id }, envio);
        }

        // ============================================
        // PUT: api/envios/5
        // Actualizar un envío existente
        // ============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEnvio(int id, Envio envio)
        {
            // Verificar que el ID de la URL coincida con el ID del objeto
            if (id != envio.Id)
            {
                return BadRequest();
            }

            // Entry(envio).State = Modified: Marca el envío como modificado
            _context.Entry(envio).State = EntityState.Modified;

            try
            {
                // Intenta guardar los cambios
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Si el envío no existe, retorna 404
                if (!EnvioExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // NoContent: Retorna 204 (operación exitosa sin contenido)
            return NoContent();
        }

        // ============================================
        // DELETE: api/envios/5
        // Eliminar un envío
        // ============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnvio(int id)
        {
            // Buscar el envío
            var envio = await _context.Envios.FindAsync(id);
            
            if (envio == null)
            {
                return NotFound();
            }

            // Remove: Elimina el envío del contexto
            _context.Envios.Remove(envio);
            
            // Guardar cambios en la BD
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ============================================
        // Método auxiliar para verificar si un envío existe
        // ============================================
        private bool EnvioExists(int id)
        {
            return _context.Envios.Any(e => e.Id == id);
        }
    }
}
