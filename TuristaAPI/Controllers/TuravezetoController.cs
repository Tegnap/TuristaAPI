using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuristaAPI.Models;
using static TuristaAPI.Controllers.UtvonalController;

namespace TuristaAPI.Controllers
{


    public class TuravezetoController : Controller
    {


        private readonly TuristadbContext _context;

        public TuravezetoController(TuristadbContext context)
        {
            _context = context;
        }




        [HttpPut("modosit")]
        public async Task<IActionResult> UpdateUtvonal(int id, Turavezeto tura)
        {
            try
            {
                var vezeto = _context.Turavezetos.FirstOrDefault(u => u.Id == id);
                if (vezeto == null)
                {
                    return NotFound("Nem azonosítható túravezető!");
                }
                vezeto.Nev = tura.Nev;
                vezeto.Telefon = tura.Telefon;
                vezeto.Email = tura.Email;
                vezeto.Minosites = tura.Minosites;

                await _context.SaveChangesAsync();
                return Ok("Sikeresen módosítás");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("torol")]
        public async Task<IActionResult> DeleteUtvonal(int id)
        {
            try
            {
                var vezeto = _context.Turavezetos.FirstOrDefault(u => u.Id == id);
                if (vezeto == null)
                {
                    return NotFound("Nem azonosítható túravezető!");
                }
                _context.Turavezetos.Remove(vezeto);
                await _context.SaveChangesAsync();
                return Ok("Sikeresen törölve");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
