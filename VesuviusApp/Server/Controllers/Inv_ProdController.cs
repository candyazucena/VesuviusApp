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
    public class Inv_ProdController : ODataController
    {
        private AppDbContext _dbContext;

        public Inv_ProdController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Inv_Prod);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Inv_Prod.Find(key));
        }

        [HttpGet("BuscaLote2/[controller]/{producto}/{lote1}")]
        public async Task<IActionResult> BuscaLote2(string producto, string lote1)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 29 },
                new SqlParameter{ParameterName = "@pProd",Value = producto.Trim() },
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value = lote1.Trim() },
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value = "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<BuscaLote2> Inv_Prod = await _dbContext.BuscaLote2.FromSqlRaw<BuscaLote2>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Inv_Prod);
        }

        [HttpPost, Route("InsertaCajas/[controller]")]
        public async Task<IActionResult> InsertaCajas([FromBody] InsertaCajas insertaCajas)
        {
            string sql = "EXECUTE sp_InsertaCajas  @pOC_NUM, @pUbicacion, @pProducto, @pLoteNitto, @pLoteProv, @pCantidad, " +
                                                  "@pFecEmbExp, @pUSUARIO, @pFolio OUTPUT, @pKeysCajas OUTPUT, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOC_NUM", Value = insertaCajas.orden.Trim() },
                new SqlParameter{ParameterName = "@pUbicacion", Value = insertaCajas.ubicacion.Trim() },
                new SqlParameter{ParameterName = "@pProducto", Value = insertaCajas.Producto.Trim() },
                new SqlParameter{ParameterName = "@pLoteNitto", Value =  insertaCajas.Lote.Trim()},
                new SqlParameter{ParameterName = "@pLoteProv", Value = insertaCajas.LoteProv.Trim()},
                new SqlParameter{ParameterName = "@pCantidad",Value =  insertaCajas.Cantidad},
                //new SqlParameter{ParameterName = "@pFecEmbExp",Value =  new SqlDateTime(insertaCajas.FechaExp).ToSqlString(), SqlDbType=SqlDbType.SmallDateTime},
                new SqlParameter{ParameterName = "@pFecEmbExp",Value =  insertaCajas.FechaExp},
                new SqlParameter{ParameterName = "@pUSUARIO",Value =  insertaCajas.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pFolio", Value = insertaCajas.folio},
                new SqlParameter{ParameterName = "@pKeysCajas",Value =  insertaCajas.KeysCajas.Trim()},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }



    }
}
