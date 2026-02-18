using Microsoft.AspNetCore.Mvc;
using TuristaAPI.Models;

namespace TuristaAPI.Controllers
{
    public class UtvonalController : Controller
    {
        private readonly TuristadbContext _context;

        public UtvonalController(TuristadbContext context)
        {
            _context = context;
        }


        public class UjUtvonal
        {
            public string Allomasok { get; set; } = null!;
            public int Tav { get; set; }
            public int Szint { get; set; }
            public int NehezsegId { get; set; }
            public Nehezseg Nehezseg { get; set; }
        }
        [HttpPost("uj")]
        public async Task<IActionResult> CreateUtvonal(UjUtvonal utvonal)
        {
            try
            {

                var utvonalak = new Utvonal
                {
                    Allomasok = utvonal.Allomasok,

                    Tav = utvonal.Tav,
                    Szint = utvonal.Szint,
                    NehezsegId = utvonal.NehezsegId,
                    Nehezseg = utvonal.Nehezseg

                    
                };



                _context.Utvonals.Add(utvonalak);
                await _context.SaveChangesAsync();
                return Ok("Utvonal sikeresen létrehozva");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        
    }
}
