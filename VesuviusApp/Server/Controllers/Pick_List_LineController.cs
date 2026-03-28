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
    public class Pick_List_LineController : ODataController
    {
        private AppDbContext _dbContext;

        public Pick_List_LineController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Pick_List_Line.Find(key));
        }

        [HttpGet("DetallePL/[controller]/{PL}")]
        public async Task<IActionResult> DetallePL(string PL)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 18 },
                new SqlParameter{ParameterName = "@pProd",Value =  "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = PL.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value = "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  0},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "VESU"}  };
            List<Pick_List_Line> pick_List_Line = await _dbContext.Pick_List_Line.FromSqlRaw<Pick_List_Line>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(pick_List_Line);
        }

        
    }
}
