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
    public class StationController : ODataController
    {
        private AppDbContext _dbContext;

        public StationController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Station);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Station.Find(key));
        }

        [HttpGet("ObtieneStation/[controller]/{Station}")]
        public async Task<IActionResult> ObtieneStation(string Station)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 110 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = Station.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<Station> station = await _dbContext.Station.FromSqlRaw<Station>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(station);
        }
    }

}