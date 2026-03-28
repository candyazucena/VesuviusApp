using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;
//using Microsoft.EntityFrameworkCore.Relational;

namespace VesuviusApp.Server.Controllers
{
    public class Prod_MstrController : ODataController
    {
        private AppDbContext _dbContext;

        public Prod_MstrController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Prod_Mstr);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Prod_Mstr.Find(key));
        }

        [HttpGet("ExisteProducto/[controller]/{producto}")]
        public async Task<IActionResult> CargarProducto(string producto)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 101 },
                new SqlParameter{ParameterName = "@pProd",Value =  producto.Trim() },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<Prod_Mstr> Prod_Mstr = await _dbContext.Prod_Mstr.FromSqlRaw<Prod_Mstr>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Prod_Mstr);
        }

        [HttpGet("ProductoDescripcion/[controller]/{producto}")]
        public async Task<IActionResult> ProductoDescripcion(string producto)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 17 },
                new SqlParameter{ParameterName = "@pProd",Value =  producto.Trim() },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<ProdDesc> Prod_Mstr = await _dbContext.ProdDesc.FromSqlRaw<ProdDesc>(sql, parms.ToArray()).ToListAsync();

            await _dbContext.SaveChangesAsync();
            return Ok(Prod_Mstr);
        }

        [HttpGet("UbiXProducto/[controller]/{producto}")]
        public async Task<IActionResult> UbiXProducto(string producto)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 112 },
                new SqlParameter{ParameterName = "@pProd",Value =  producto.Trim() },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<Prod_Mstr> Prod_Mstr = await _dbContext.Prod_Mstr.FromSqlRaw<Prod_Mstr>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Prod_Mstr);
        }

    }
}
