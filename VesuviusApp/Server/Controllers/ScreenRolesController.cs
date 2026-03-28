using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Controllers
{
    public class ScreenRolesController : ODataController
    {
        private AppDbContext dbContext;

        public ScreenRolesController(AppDbContext _dbcontext)
        {
            dbContext = _dbcontext;

        }
        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(dbContext.ScreenRoles);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(dbContext.ScreenRoles.Find(key));
        }
        public async Task<IActionResult> Post([FromBody] ScreenRoles screenRoles)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            dbContext.ScreenRoles.Add(screenRoles);
            await dbContext.SaveChangesAsync();
            return Ok(screenRoles);
        }
        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<ScreenRoles> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var screenRoles = await dbContext.ScreenRoles.FindAsync(key);
            delta.Patch(screenRoles);
            dbContext.ScreenRoles.Update(screenRoles);
            await dbContext.SaveChangesAsync();
            return Ok(screenRoles);
        }
        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var screenRoles = dbContext.ScreenRoles.Where(x => x.RolesId == key);
            dbContext.ScreenRoles.RemoveRange(screenRoles);
            await dbContext.SaveChangesAsync();
            return Ok(screenRoles);
        }
        public async Task<IActionResult> Put(Guid key, [FromBody] ScreenRoles screenRoles)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (key != screenRoles.Id)
            {
                return BadRequest();
            }

            try
            {
                var p = dbContext.Update(screenRoles);
                await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
            return Updated(screenRoles);
        }
    }
}
