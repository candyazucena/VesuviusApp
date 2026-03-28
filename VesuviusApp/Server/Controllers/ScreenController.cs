using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Controllers
{
    public class ScreenController : ODataController
    {
        private AppDbContext dbContext;

        public ScreenController(AppDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(dbContext.Screen.AsNoTracking());
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(dbContext.Screen.Find(key));
        }

        public async Task<IActionResult> Post([FromBody] Screen screen)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            dbContext.Screen.Add(screen);
            await dbContext.SaveChangesAsync();
            return Ok(screen);
        }
        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<Screen> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var screen = await dbContext.Screen.FindAsync(key);
            delta.Patch(screen);
            dbContext.Screen.Update(screen);
            await dbContext.SaveChangesAsync();
            return Ok(screen);
        }
        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var screen = await dbContext.Screen.FindAsync(key);
            dbContext.Screen.Remove(screen);
            await dbContext.SaveChangesAsync();
            return Ok(screen);
        }
        public async Task<IActionResult> Put(Guid key, [FromBody] Screen screen)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (key != screen.Id)
            {
                return BadRequest();
            }

            try
            {
                var p = dbContext.Update(screen);
                await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
            return Updated(screen);
        }
    }
}
