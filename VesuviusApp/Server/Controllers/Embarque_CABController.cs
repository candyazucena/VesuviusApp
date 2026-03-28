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
    public class Embarque_CABController : ODataController
    {
        private AppDbContext _dbContext;

        public Embarque_CABController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

   
        [HttpGet("ConsultaEmbarque/[controller]/{opcion}/{usuario}")]
        public async Task<IActionResult> ConsultaEmbarque(int opcion, string usuario)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pProd",Value = ""},
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value = usuario.Trim() },
                new SqlParameter{ParameterName = "@pCantidad",Value = 0},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<NumEmbarque> Embarque = await _dbContext.NumEmbarque.FromSqlRaw<NumEmbarque>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Embarque);
        }


        [HttpGet("CreaNumEmbarque/[controller]/{opcion}/{Fecha}")]
        public async Task<IActionResult> CreaNumEmbarque(int opcion, string Fecha)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pProd",Value = ""},
                new SqlParameter{ParameterName = "@OC_NUM", Value = Fecha.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value = ""},
                new SqlParameter{ParameterName = "@pCantidad",Value = 0},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<NumEmbarque> EmbarqueList = await _dbContext.NumEmbarque.FromSqlRaw<NumEmbarque>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(EmbarqueList);
        }

        [HttpGet("CreaCabeceroEmbarque/[controller]/{opcion}/{NumEmbarque}/{usuario}")]
        public async Task<IActionResult> CreaCabeceroEmbarque(int opcion, string NumEmbarque, string usuario)
        {
            string sql = "EXECUTE SP_IngresarCabeceroDeEmbarques @pOpcion, @pNumEmbarque, @pLotSerial, @pCantidad, @pTrans, @pUsuario";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pNumEmbarque", Value = NumEmbarque},
                new SqlParameter{ParameterName = "@pLotSerial", Value = ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  0},
                new SqlParameter{ParameterName = "@pTrans",Value =  ""},
                new SqlParameter{ParameterName = "@pUsuario", Value = usuario } };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }
    }
}
