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
    public class Lectura_QRController : ODataController
    {
        private AppDbContext _dbContext;

        public Lectura_QRController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Lectura_QR);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Lectura_QR.Find(key));
        }

        //[HttpGet("CajasInventario/[controller]/{orden}/{usuario}/{ubicacion}/{TipoOrden}")]
        //public async Task<IActionResult> CargarCajas(string orden, string usuario, string ubicacion, string TipoOrden)
        //{
        //    string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
        //                                          ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

        //    List<SqlParameter> parms = new List<SqlParameter>
        //{       // Create parameters    
        //        new SqlParameter{ParameterName = "@pOpcion", Value = 26 },
        //        new SqlParameter{ParameterName = "@pProd",Value = "" },
        //        new SqlParameter{ParameterName = "@OC_NUM", Value = orden.Trim() },
        //        new SqlParameter{ParameterName = "@pUsuario",Value =  usuario.Trim() },
        //        new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
        //        new SqlParameter{ParameterName = "@pLinea", Value = ""},
        //        new SqlParameter{ParameterName = "@pUbicacion", Value = ubicacion.Trim() },
        //        new SqlParameter{ParameterName = "@pLote1",Value =  ""},
        //        new SqlParameter{ParameterName = "@pLote2", Value = ""},
        //        new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
        //        new SqlParameter{ParameterName = "@pTipoOrden",Value =  TipoOrden.Trim() },
        //        new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
        //    List<Cons_Inv_Prod_Cajas> Inv_Prod_Cajas = await _dbContext.Cons_Inv_Prod_Cajas.FromSqlRaw<Cons_Inv_Prod_Cajas>(sql, parms.ToArray()).ToListAsync();
        //    await _dbContext.SaveChangesAsync();
        //    return Ok(Inv_Prod_Cajas);
        //}

        //[HttpPost, Route("Secuencia/[controller]")]
        [HttpGet("Secuencia/[controller]/{producto}")]
        //public async Task<IActionResult> Secuencia([FromBody] Lectura_QR lectura_QR)
        public async Task<IActionResult> Secuencia(string producto)
        {
            string sql = "EXECUTE sp_ConsultaSecuencias  @pOpcion, @pProducto, @pSecuencia, @pRFB, @pUsuario, " +
                "@pIdCliente, @pKey, @Num_Tarima";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = "1" },
                new SqlParameter{ParameterName = "@pProducto", Value = producto.Trim() },
                new SqlParameter{ParameterName = "@pSecuencia", Value =  ""},
                new SqlParameter{ParameterName = "@pRFB", Value =""},
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"},
                new SqlParameter{ParameterName = "@pKey",Value =  ""},
                new SqlParameter{ParameterName = "@Num_Tarima", Value = 0}  };
            List<ErrorSecuencia> ErrorSecuencia = await _dbContext.ErrorSecuencia.FromSqlRaw<ErrorSecuencia>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ErrorSecuencia);
        }
        public async Task<IActionResult> Post([FromBody] Lectura_QR Lectura_QR)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                _dbContext.Lectura_QR.Add(Lectura_QR);
                await _dbContext.SaveChangesAsync();
                return Ok(Lectura_QR);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<Lectura_QR> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Lectura_QR = await _dbContext.Lectura_QR.FindAsync(key);
            delta.Patch(Lectura_QR);
            _dbContext.Lectura_QR.Update(Lectura_QR);
            await _dbContext.SaveChangesAsync();
            return Ok(Lectura_QR);
        }

        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Lectura_QR = await _dbContext.Lectura_QR.FindAsync(key);
            _dbContext.Lectura_QR.Remove(Lectura_QR);
            await _dbContext.SaveChangesAsync();
            return Ok(Lectura_QR);
        }

    }
}
