using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Controllers
{

    public class RolesController : ODataController
    {
        private AppDbContext _dbContext;

        public RolesController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Roles);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Roles.Find(key));
        }

        public async Task<IActionResult> Post([FromBody] Roles roles)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _dbContext.Roles.Add(roles);
            await _dbContext.SaveChangesAsync();
            return Ok(roles);
        }

        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<Roles> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var roles = await _dbContext.Roles.FindAsync(key);
            delta.Patch(roles);
            _dbContext.Roles.Update(roles);
            await _dbContext.SaveChangesAsync();
            return Ok(roles);
        }

        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var roles = await _dbContext.Roles.FindAsync(key);
            _dbContext.Roles.Remove(roles);
            await _dbContext.SaveChangesAsync();
            return Ok(roles);
        }

        public async Task<IActionResult> Put(Guid key, [FromBody] Roles roles)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (key != roles.Id)
            {
                return BadRequest();
            }

            try
            {
                var p = _dbContext.Update(roles);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
            return Updated(roles);
        }
    }

}
