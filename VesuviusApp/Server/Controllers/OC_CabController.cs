using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Controllers
{
    public class OC_CabController : ODataController
    {
        private AppDbContext _dbContext;

        public OC_CabController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.OC_Cab);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.OC_Cab.Find(key));
        }

        [HttpGet("ValidaOrdUnica/[controller]/{orden}/{usuario}")]
        public async Task<IActionResult> ValidaOrdUnica(string orden, string usuario)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 6 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  usuario.Trim() },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<OC_CabUsuario> OC_CabUsuario = await _dbContext.OC_CabUsuario.FromSqlRaw<OC_CabUsuario>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(OC_CabUsuario);
        }

        [HttpGet("CargaOrdPT/[controller]/{TipoOrden}")]
        public async Task<IActionResult> CargaOrdPT(string TipoOrden)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 1 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  TipoOrden.Trim()},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<NumOC_Cab> NumOC_Cab = await _dbContext.NumOC_Cab.FromSqlRaw<NumOC_Cab>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(NumOC_Cab);
        }

        
        [HttpPost, Route("CierraOrden/[controller]")]
        public async Task<IActionResult> CierraOrden([FromBody] CierraOrdenCompleta cierraOrdenCompleta)
        {
            string sql = "EXECUTE sp_CierraOrden @pOC_NUM, @pUSUARIO, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters                    
                new SqlParameter{ParameterName = "@pOC_NUM", Value = cierraOrdenCompleta.orden.Trim() },
                new SqlParameter{ParameterName = "@pUSUARIO",Value =  cierraOrdenCompleta.usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdCliente", Value = cierraOrdenCompleta.cliente.Trim() }  };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }


        public async Task<IActionResult> Post([FromBody] OC_Cab OC_Cab)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                _dbContext.OC_Cab.Add(OC_Cab);
                await _dbContext.SaveChangesAsync();
                return Ok(OC_Cab);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<OC_Cab> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var OC_Cab = await _dbContext.OC_Cab.FindAsync(key);
            delta.Patch(OC_Cab);
            _dbContext.OC_Cab.Update(OC_Cab);
            await _dbContext.SaveChangesAsync();
            return Ok(OC_Cab);
        }

        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var OC_Cab = await _dbContext.OC_Cab.FindAsync(key);
            _dbContext.OC_Cab.Remove(OC_Cab);
            await _dbContext.SaveChangesAsync();
            return Ok(OC_Cab);
        }

    }
}
