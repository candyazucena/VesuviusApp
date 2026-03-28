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
    public class EmbarqueController : ODataController
    {
        private AppDbContext _dbContext;

        public EmbarqueController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("Embarque/[controller]/{opcion}/{NumEmbarque}/{LotSerial}/{Cantidad}/{Trans1}/{usuario}")]
        public async Task<IActionResult> Embarque(int opcion, string NumEmbarque, string LotSerial, int Cantidad, string Trans1, string usuario)
        {
            string sql = "EXECUTE sp_Embarques @pOpcion, @pNumEmbarque, @pLotSerial, @pCantidad, @pTrans, @pUsuario";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pNumEmbarque", Value = NumEmbarque},
                new SqlParameter{ParameterName = "@pLotSerial", Value = LotSerial},
                new SqlParameter{ParameterName = "@pCantidad",Value =  Cantidad},
                new SqlParameter{ParameterName = "@pTrans",Value =  Trans1},
                new SqlParameter{ParameterName = "@pUsuario", Value = usuario } };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }


        [HttpGet("ConsultaEmbarcado/[controller]/{opcion}/{PL1}/{Trans1}")]
        public async Task<IActionResult> ConsultaEmbarcado(int opcion, string PL1, string Trans1)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pProd",Value = Trans1.Trim()},
                new SqlParameter{ParameterName = "@OC_NUM", Value = PL1.Trim()},
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value = 0},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<Inv_Prod_Cajas> Llave = await _dbContext.Inv_Prod_Cajas.FromSqlRaw<Inv_Prod_Cajas>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Llave);
        }
        

        [HttpGet("ConfirmaEmbarque/[controller]/{opcion}/{NumEmbarque}/{LotSerial}/{Cantidad}/{Trans1}/{usuario}")]
        public async Task<IActionResult> ConfirmaEmbarque(int opcion, string NumEmbarque, string LotSerial, int Cantidad, string Trans1, string usuario)
        {
            string sql = "EXECUTE sp_Embarques @pOpcion, @pNumEmbarque, @pLotSerial, @pCantidad, @pTrans, @pUsuario";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pNumEmbarque", Value = NumEmbarque},
                new SqlParameter{ParameterName = "@pLotSerial", Value = LotSerial},
                new SqlParameter{ParameterName = "@pCantidad",Value =  Cantidad},
                new SqlParameter{ParameterName = "@pTrans",Value =  Trans1},
                new SqlParameter{ParameterName = "@pUsuario", Value = usuario } };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpGet("ConfirmaEmbarque/[controller]/{opcion}/{NumEmbarque}/{LotSerial}/{Cantidad}/{Trans1}/{usuario}")]
        public async Task<IActionResult> EmbarqueXCerrarList(string Emb)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 1 },
                new SqlParameter{ParameterName = "@pProd",Value = ""},
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value = 0},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<Inv_Prod_Cajas> Llave = await _dbContext.Inv_Prod_Cajas.FromSqlRaw<Inv_Prod_Cajas>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Llave);
        }

    }
}
