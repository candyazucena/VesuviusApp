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
    public class TransportesController : ODataController
    {
        private AppDbContext _dbContext;

        public TransportesController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("BuscarTransportes/[controller]/{opcion}")]
        public async Task<IActionResult> BuscarTransportes(int opcion)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value ="" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value = ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<Transportes> Transportes = await _dbContext.Transportes.FromSqlRaw<Transportes>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Transportes);
        }        

    }
}
