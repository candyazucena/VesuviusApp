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
    public class OC_DetalleController : ODataController
    {
        private AppDbContext _dbContext;

        public OC_DetalleController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.OC_Detalle);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.OC_Detalle.Find(key));
        }

        [HttpGet("DetalleOrden/[controller]/{orden}")]
        public async Task<IActionResult> CargarDetalle_SP1(string orden)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 3 },
                new SqlParameter{ParameterName = "@pProd",Value =  "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden },
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "VESU"}  };
            List<OC_Detalle> oc_Detalle = await _dbContext.OC_Detalle.FromSqlRaw<OC_Detalle>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(oc_Detalle);
        }

        [HttpGet("ValidaCantidadLinea/[controller]/{producto}/{orden}")]
        public async Task<IActionResult> ValidaCantidadLinea(string producto, string orden)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 7 },
                new SqlParameter{ParameterName = "@pProd",Value =  producto.Trim() },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "VESU"}  };
            List<ValCantLinea> ValCantLinea = await _dbContext.ValCantLinea.FromSqlRaw<ValCantLinea>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ValCantLinea);
        }

        [HttpGet("ValidaOrdenCompleta/[controller]/{orden}")]
        public async Task<IActionResult> ValidaOrdenCompleta(string orden)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 11 },
                new SqlParameter{ParameterName = "@pProd",Value =  "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "VESU"}  };
            List<CierraOrden> CierraOrden = await _dbContext.CierraOrden.FromSqlRaw<CierraOrden>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(CierraOrden);
        }

        public async Task<IActionResult> Post([FromBody] OC_Detalle oc_Detalle)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                _dbContext.OC_Detalle.Add(oc_Detalle);
                await _dbContext.SaveChangesAsync();
                return Ok(oc_Detalle);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<OC_Detalle> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var oc_Detalle = await _dbContext.OC_Detalle.FindAsync(key);
            delta.Patch(oc_Detalle);
            _dbContext.OC_Detalle.Update(oc_Detalle);
            await _dbContext.SaveChangesAsync();
            return Ok(oc_Detalle);
        }

        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var oc_Detalle = await _dbContext.OC_Detalle.FindAsync(key);
            _dbContext.OC_Detalle.Remove(oc_Detalle);
            await _dbContext.SaveChangesAsync();
            return Ok(oc_Detalle);
        }

    }
}
