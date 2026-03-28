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
    public class PutAwaitListController : ODataController
    {
        private AppDbContext _dbContext;
        public PutAwaitListController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("CargaOrdPutAwait/[controller]")]
        public async Task<IActionResult> CargaOrdPutAwait()
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 113 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value = "CS"},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<NumOC_Cab> NumOC_Cab = await _dbContext.NumOC_Cab.FromSqlRaw<NumOC_Cab>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(NumOC_Cab);
        }

        [HttpGet("CargaDetOrdPutAwait/[controller]/{orden}")]
        public async Task<IActionResult> CargaDetOrdPutAwait(string orden)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 114 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden},
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value = ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<PutAwaitList> PutAwait = await _dbContext.PutAwaitList.FromSqlRaw<PutAwaitList>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(PutAwait);
        }

        
        [HttpGet("ConsultaUbiSugeridaOnClick/[controller]/{orden}/{lote2}")]
        public async Task<IActionResult> ConsultaUbiSugeridaOnClick(string orden, string lote2)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 115 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden.ToString()},
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = lote2.ToString()},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value = ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<PutAwaitList> PutAwait = await _dbContext.PutAwaitList.FromSqlRaw<PutAwaitList>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(PutAwait);
        }

        [HttpPost, Route("GeneraPutAwait/[controller]")]
        public async Task<IActionResult> GeneraPutAwait([FromBody] CreaPutAwait creaPutAwait)
        {
            string sql = "EXECUTE SP_GenerarPutAwait @pOC_NUM, @pUsuario";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters                    
                new SqlParameter{ParameterName = "@pOC_NUM", Value = creaPutAwait.Ola_Num.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  creaPutAwait.Usuario_ID.Trim() } };
            List<ErrorCC> ErrorCCList = await _dbContext.ErrorCC.FromSqlRaw<ErrorCC>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ErrorCCList);
        }

        [HttpPost, Route("CierrePutAwaitLine/[controller]")]
        public async Task<IActionResult> CierrePutAwaitLine([FromBody] CierraPutAwait cierraPutAwait)
        {
            string sql = "EXECUTE sp_CierrePutAwaitLine  @pOpcion, @pOla_Num, @pProducto, @pLoteNitto, @pLoteProv," +
                "@pUbiOrigen, @pUbiDestino";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = cierraPutAwait.Opcion },
                new SqlParameter{ParameterName = "@pOla_Num", Value = cierraPutAwait.Ola_Num.Trim() },
                new SqlParameter{ParameterName = "@pProducto", Value = cierraPutAwait.Producto.Trim() },
                new SqlParameter{ParameterName = "@pLoteNitto", Value = cierraPutAwait.Lote_ND.Trim() },
                new SqlParameter{ParameterName = "@pLoteProv", Value = cierraPutAwait.Lote_Prov.Trim()},                
                new SqlParameter{ParameterName = "@pUbiOrigen",Value =  cierraPutAwait.Ubi_Actual.Trim() },
                new SqlParameter{ParameterName = "@pUbiDestino",Value =  cierraPutAwait.Ubi_Sugerida.Trim() } };
            List<Error> CambiaUbiErrorCaja = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(CambiaUbiErrorCaja);
        }

        [HttpPost, Route("GenerarPutAwaitPLReversa/[controller]")]
        public async Task<IActionResult> GenerarPutAwaitPLReversa([FromBody] CreaPutAwaitKey creaPutAwaitKey)
        {
            string sql = "EXECUTE SP_GenerarPutAwaitPLReversa @pOpcion, @pOC_NUM, @pUsuario, @pKey";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters                    
                new SqlParameter{ParameterName = "@pOpcion", Value = creaPutAwaitKey.opcion.Trim() },
                new SqlParameter{ParameterName = "@pOC_NUM", Value = creaPutAwaitKey.Ola_Num.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  creaPutAwaitKey.Usuario_ID.Trim() },
                new SqlParameter{ParameterName = "@pkey",Value =  creaPutAwaitKey.key } };

            List<ErrorCC> ErrorCCList = await _dbContext.ErrorCC.FromSqlRaw<ErrorCC>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ErrorCCList);
        }

    }
}
