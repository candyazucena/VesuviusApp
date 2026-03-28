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
    public class Ubi_MstrController : ODataController
    {
        private AppDbContext _dbContext;

        public Ubi_MstrController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Ubi_Mstr);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Ubi_Mstr.Find(key));
        }

        [HttpGet("DetalleUbicacion/[controller]/{Opcion}/{Producto}/{strUbicLike}")]
        public async Task<IActionResult> CargarUbicaciones(int Opcion, string Producto, string strUbicLike)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                              ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
            {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = Opcion },
                new SqlParameter{ParameterName = "@pProd",Value =  Producto },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  strUbicLike},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "VESU"}  };

            List<CompUbicacion> ubi_Mstr = await _dbContext.CompUbicacion.FromSqlRaw<CompUbicacion>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ubi_Mstr);
        }

        [HttpGet("ValidaUbiSecundaria/[controller]/{ubicacion}")]
        public async Task<IActionResult> ValidaUbiSecundaria(string ubicacion)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 37 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ubicacion.Trim() },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<TotUbi> TotUbi = await _dbContext.TotUbi.FromSqlRaw<TotUbi>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(TotUbi);
        }

        [HttpGet("ValidaUbi/[controller]/{ubicacion}")]
        public async Task<IActionResult> ValidaUbi(string ubicacion)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 45 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ubicacion.Trim() },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<ValUbi> ValUbi = await _dbContext.ValUbi.FromSqlRaw<ValUbi>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ValUbi);
        }

        public async Task<IActionResult> Post([FromBody] Ubi_Mstr ubi_Mstr)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                _dbContext.Ubi_Mstr.Add(ubi_Mstr);
                await _dbContext.SaveChangesAsync();
                return Ok(ubi_Mstr);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<Ubi_Mstr> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var ubi_Mstr = await _dbContext.Ubi_Mstr.FindAsync(key);
            delta.Patch(ubi_Mstr);
            _dbContext.Ubi_Mstr.Update(ubi_Mstr);
            await _dbContext.SaveChangesAsync();
            return Ok(ubi_Mstr);
        }

        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var ubi_Mstr = await _dbContext.Ubi_Mstr.FindAsync(key);
            _dbContext.Ubi_Mstr.Remove(ubi_Mstr);
            await _dbContext.SaveChangesAsync();
            return Ok(ubi_Mstr);
        }

    }
}
