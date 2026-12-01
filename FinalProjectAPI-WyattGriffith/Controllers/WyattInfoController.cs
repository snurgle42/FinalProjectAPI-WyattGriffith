using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinalProjectAPI_WyattGriffith.Data;
using FinalProjectAPI_WyattGriffith.Models;

namespace FinalProjectAPI_WyattGriffith.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WyattInfoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WyattInfoController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(_context.wyattinfo.Take(5).ToList());
            }
            var wyattinfo = _context.wyattinfo.Find(id);
            if (wyattinfo == null)
            {
                return NotFound();
            }
            return Ok(wyattinfo);
        }
        [HttpPost]
        public IActionResult Post(wyattinfo info)
        {
            _context.wyattinfo.Add(info);
            _context.SaveChanges();
            return Ok(info);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var wyattinfo = _context.wyattinfo.Find(id);
            if (wyattinfo == null)
            {
                return NotFound();
            }
            _context.wyattinfo.Remove(wyattinfo);
            _context.SaveChanges();
            return Ok(wyattinfo);
        }
        [HttpPut]
        public IActionResult Put(wyattinfo info)
        {
            _context.wyattinfo.Update(info);
            _context.SaveChanges();

            return Ok(info);
        }


    }
}
