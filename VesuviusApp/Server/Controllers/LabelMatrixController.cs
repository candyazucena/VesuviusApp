using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VesuviusApp.Server.Controllers
{
    public class LabelMatrixController : ODataController
    {
        private AppDbContext _dbContext;

        public LabelMatrixController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost, Route("InsertaRegEtiqueta/[controller]")]        
        public async Task<IActionResult> InsertaRegEtiqueta([FromBody] LabelMatrix labelMatrix)
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                try
                {
                    _dbContext.LabelMatrix.Add(labelMatrix);
                    await _dbContext.SaveChangesAsync();
                    return Ok(labelMatrix);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.ToString());
                }
            }
            
    }
}
