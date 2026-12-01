using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinalProjectAPI_WyattGriffith.Data;
using FinalProjectAPI_WyattGriffith.Models;

namespace FinalProjectAPI_WyattGriffith.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class videogamecontroller : ControllerBase
    {
        private readonly AppDbContext _context;
        public videogamecontroller(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(_context.videogameinfo.Take(5).ToList());
            }
            var videogameinfo = _context.videogameinfo.Find(id);
            if (videogameinfo == null)
            {
                return NotFound();
            }
            return Ok(videogameinfo);
        }
        [HttpPost]
        public IActionResult Post(videogameinfo info)
        {
            _context.videogameinfo.Add(info);
            _context.SaveChanges();
            return Ok(info);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var videogameinfo = _context.videogameinfo.Find(id);
            if (videogameinfo == null)
            {
                return NotFound();
            }
            _context.videogameinfo.Remove(videogameinfo);
            _context.SaveChanges();
            return Ok(videogameinfo);
        }
        [HttpPut]
        public IActionResult Put(videogameinfo info)
        {
            _context.videogameinfo.Update(info);
            _context.SaveChanges();

            return Ok(info);
        }

    }
}
