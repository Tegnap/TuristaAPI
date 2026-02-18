using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuristaAPI.Models;

namespace TuristaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TuraController : ControllerBase
    {
        private readonly TuristadbContext _context;

        public TuraController(TuristadbContext context)
        {
            _context = context;
        }


        [HttpGet("All")]
        public async Task<IActionResult> GetAllTuras() 
        {
           try
            {
                var turak = _context.Turas.Include(t => t.Turavezeto).Include(t => t.Utvonal).ThenInclude(u => u.Nehezseg).ToList();
                return Ok(turak);
            }       
            catch (Exception ex)
            {
                
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ById{id}")]
        public async Task<IActionResult> GetTuras(int id)
        {
            try
            {
                var tura = _context.Turas
                               .Include(t => t.Turavezeto)
                               .FirstOrDefault(t => t.Id == id);

                if (tura == null)
                {
                    return NotFound("Nincsen ilyen tura");
                }
                var eredmeny = new
                {
                    id = tura.Id,
                    idopont = tura.Idopont,
                    turavezeto = tura.Turavezeto.Nev,
                    koltseg = tura.Koltseg

                };
                return Ok(eredmeny);
            }
            catch (Exception ex)
            {

                return BadRequest(ex);
            }
            

        }

       














    }
}
