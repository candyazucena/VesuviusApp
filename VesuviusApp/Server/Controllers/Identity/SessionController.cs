using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Controllers.Identity
{
    //[Route("api/[controller]")]
    public class SessionController : ODataController
    {
        private readonly AppDbContext _dbContext;

        public SessionController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        //public async Task<IActionResult> Login()
        //{

        //}
        public static string sha256_hash(string value)
        {
            StringBuilder Sb = new StringBuilder();
            using (var hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (byte b in result)
                    Sb.Append(b.ToString("x2"));
            }
            return Sb.ToString();
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Session session)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                _dbContext.Session.Add(session);
                await _dbContext.SaveChangesAsync();
                return Ok(session);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put(Guid key, [FromBody] Session session)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (key != session.Id)
            {
                return BadRequest();
            }
            try
            {
                var p = _dbContext.Update(session);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
            return Updated(session);
        }

        [EnableQuery]

        public IActionResult Get()
        {
            return Ok(_dbContext.Session);
        }

        [EnableQuery]
        //[Route("{key}")]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Session.Find(key));
        }
    }
}
