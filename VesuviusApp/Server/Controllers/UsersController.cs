using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Controllers
{

    public class UsersController : ODataController
    {
        private AppDbContext dbContext;

        public UsersController(AppDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(dbContext.Users);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(dbContext.Users.Find(key));
        }

        public async Task<IActionResult> Post([FromBody] Users users)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            dbContext.Users.Add(users);
            await dbContext.SaveChangesAsync();
            return Ok(users);
        }
        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<Users> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await dbContext.Users.FindAsync(key);
            delta.Patch(user);
            dbContext.Users.Update(user);
            await dbContext.SaveChangesAsync();
            return Ok(user);
        }
        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await dbContext.Users.FindAsync(key);
            dbContext.Users.Remove(user);
            await dbContext.SaveChangesAsync();
            return Ok(user);
        }
        public async Task<IActionResult> Put(Guid key, [FromBody] Users users)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (key != users.Id)
            {
                return BadRequest();
            }

            try
            {
                var p = dbContext.Update(users);
                await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
            return Updated(users);
        }
    }
}
