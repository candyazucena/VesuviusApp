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
    public class Pick_ListController : ODataController
    {
        private AppDbContext _dbContext;

        public Pick_ListController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Pick_List);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Pick_List.Find(key));
        }


        [HttpPost, Route("InsertaCajas_Pickeo/[controller]")]
        public async Task<IActionResult> InsertaCajas_Pickeo([FromBody] InsertaCajasPickeo insertaCajasPickeo)
        {
            string sql = "EXECUTE sp_InsertaCajas_Pickeo @pOpcion, @pPL, @pPLinea, @pProducto, @pUbiOrig, @pUbiReal, " +
                "@pLoteNitto, @pLoteNDReal, @pLoteProv, @pLotePReal, @pCantidad, @pUSUARIO, @pIdKey, @pTipoAfecta, " +
                "@Stage, @pFolio OUTPUT, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = insertaCajasPickeo.Opcion },
                new SqlParameter{ParameterName = "@pPL", Value = insertaCajasPickeo.PL.Trim() },
                new SqlParameter{ParameterName = "@pPLinea", Value = insertaCajasPickeo.Linea.Trim() },
                new SqlParameter{ParameterName = "@pProducto", Value = insertaCajasPickeo.Producto.Trim()},
                new SqlParameter{ParameterName = "@pUbiOrig", Value = insertaCajasPickeo.UbiOrig.Trim()},
                new SqlParameter{ParameterName = "@pUbiReal", Value = insertaCajasPickeo.UbiReal.Trim()},
                new SqlParameter{ParameterName = "@pLoteNitto", Value = insertaCajasPickeo.LoteNitto.Trim()},
                new SqlParameter{ParameterName = "@pLoteNDReal", Value = insertaCajasPickeo.LoteNDReal.Trim()},
                new SqlParameter{ParameterName = "@pLoteProv", Value = insertaCajasPickeo.LoteProv.Trim()},
                new SqlParameter{ParameterName = "@pLotePReal", Value = insertaCajasPickeo.LotePReal.Trim()},
                new SqlParameter{ParameterName = "@pCantidad", Value = insertaCajasPickeo.Cantidad },
                new SqlParameter{ParameterName = "@pUsuario",Value =  insertaCajasPickeo.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdKey", Value = insertaCajasPickeo.Key.Trim()},
                new SqlParameter{ParameterName = "@pTipoAfecta", Value = insertaCajasPickeo.TipoAfecta.Trim()},
                new SqlParameter{ParameterName = "@Stage", Value = insertaCajasPickeo.Stage.Trim()},
                new SqlParameter{ParameterName = "@pFolio", Value = insertaCajasPickeo.Folio},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu" }  };
            List<ErrorPL> ErrorPL = await _dbContext.ErrorPL.FromSqlRaw<ErrorPL>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ErrorPL);
        }
        [HttpPost, Route("InsertaCajas_Pickeo_Op2/[controller]")]
        public async Task<IActionResult> InsertaCajas_Pickeo_Op2([FromBody] InsertaCajasPickeo insertaCajasPickeo)
        {
            string sql = "EXECUTE sp_InsertaCajas_Pickeo @pOpcion, @pPL, @pPLinea, @pProducto, @pUbiOrig, @pUbiReal, " +
                "@pLoteNitto, @pLoteNDReal, @pLoteProv, @pLotePReal, @pCantidad, @pUSUARIO, @pIdKey, @pTipoAfecta, " +
                "@Stage, @pFolio OUTPUT, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = insertaCajasPickeo.Opcion },
                new SqlParameter{ParameterName = "@pPL", Value = insertaCajasPickeo.PL.Trim() },
                new SqlParameter{ParameterName = "@pPLinea", Value = insertaCajasPickeo.Linea.Trim() },
                new SqlParameter{ParameterName = "@pProducto", Value = insertaCajasPickeo.Producto.Trim()},
                new SqlParameter{ParameterName = "@pUbiOrig", Value = insertaCajasPickeo.UbiOrig.Trim()},
                new SqlParameter{ParameterName = "@pUbiReal", Value = insertaCajasPickeo.UbiReal.Trim()},
                new SqlParameter{ParameterName = "@pLoteNitto", Value = insertaCajasPickeo.LoteNitto.Trim()},
                new SqlParameter{ParameterName = "@pLoteNDReal", Value = insertaCajasPickeo.LoteNDReal.Trim()},
                new SqlParameter{ParameterName = "@pLoteProv", Value = insertaCajasPickeo.LoteProv.Trim()},
                new SqlParameter{ParameterName = "@pLotePReal", Value = insertaCajasPickeo.LotePReal.Trim()},
                new SqlParameter{ParameterName = "@pCantidad", Value = insertaCajasPickeo.Cantidad },
                new SqlParameter{ParameterName = "@pUsuario",Value =  insertaCajasPickeo.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdKey", Value = insertaCajasPickeo.Key.Trim()},
                new SqlParameter{ParameterName = "@pTipoAfecta", Value = insertaCajasPickeo.TipoAfecta.Trim()},
                new SqlParameter{ParameterName = "@Stage", Value = insertaCajasPickeo.Stage.Trim()},
                new SqlParameter{ParameterName = "@pFolio", Value = insertaCajasPickeo.Folio},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu" }  };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpPost, Route("InsertaCajas_Pickeo_Op3/[controller]")]
        public async Task<IActionResult> InsertaCajas_Pickeo_Op3([FromBody] InsertaCajasPickeo insertaCajasPickeo)
        {
            string sql = "EXECUTE sp_InsertaCajas_Pickeo @pOpcion, @pPL, @pPLinea, @pProducto, @pUbiOrig, @pUbiReal, " +
                "@pLoteNitto, @pLoteNDReal, @pLoteProv, @pLotePReal, @pCantidad, @pUSUARIO, @pIdKey, @pTipoAfecta, " +
                "@Stage, @pFolio OUTPUT, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = insertaCajasPickeo.Opcion },
                new SqlParameter{ParameterName = "@pPL", Value = insertaCajasPickeo.PL.Trim() },
                new SqlParameter{ParameterName = "@pPLinea", Value = insertaCajasPickeo.Linea.Trim() },
                new SqlParameter{ParameterName = "@pProducto", Value = insertaCajasPickeo.Producto.Trim()},
                new SqlParameter{ParameterName = "@pUbiOrig", Value = insertaCajasPickeo.UbiOrig.Trim()},
                new SqlParameter{ParameterName = "@pUbiReal", Value = insertaCajasPickeo.UbiReal.Trim()},
                new SqlParameter{ParameterName = "@pLoteNitto", Value = insertaCajasPickeo.LoteNitto.Trim()},
                new SqlParameter{ParameterName = "@pLoteNDReal", Value = insertaCajasPickeo.LoteNDReal.Trim()},
                new SqlParameter{ParameterName = "@pLoteProv", Value = insertaCajasPickeo.LoteProv.Trim()},
                new SqlParameter{ParameterName = "@pLotePReal", Value = insertaCajasPickeo.LotePReal.Trim()},
                new SqlParameter{ParameterName = "@pCantidad", Value = insertaCajasPickeo.Cantidad },
                new SqlParameter{ParameterName = "@pUsuario",Value =  insertaCajasPickeo.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdKey", Value = insertaCajasPickeo.Key.Trim()},
                new SqlParameter{ParameterName = "@pTipoAfecta", Value = insertaCajasPickeo.TipoAfecta.Trim()},
                new SqlParameter{ParameterName = "@Stage", Value = insertaCajasPickeo.Stage.Trim()},
                new SqlParameter{ParameterName = "@pFolio", Value = insertaCajasPickeo.Folio},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu" }  };
            List<ErrorPL3> ErrorPL3 = await _dbContext.ErrorPL3.FromSqlRaw<ErrorPL3>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ErrorPL3);
        }
        
        
        [HttpPost, Route("InsertaPallets_Pickeo/[controller]")]
        public async Task<IActionResult> InsertaPallets_Pickeo([FromBody] InsertaPalletsPickeo insertaPalletsPickeo)
        {
            string sql = "EXECUTE sp_InsertaPallets_Pickeo @pOpcion, @pPL, @pAlmacen, @pUsuario, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = insertaPalletsPickeo.Opcion },
                new SqlParameter{ParameterName = "@pPL", Value = insertaPalletsPickeo.PL.Trim() },
                new SqlParameter{ParameterName = "@pAlmacen", Value = insertaPalletsPickeo.Almacen.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  insertaPalletsPickeo.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu" }  };
            List<ErrorPL3> Error = await _dbContext.ErrorPL3.FromSqlRaw<ErrorPL3>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpPost, Route("InsertaPallets_Pickeo2/[controller]")]
        public async Task<IActionResult> InsertaPallets_Pickeo2([FromBody] InsertaPalletsPickeo insertaPalletsPickeo)
        {
            string sql = "EXECUTE sp_InsertaPallets_Pickeo @pOpcion, @pPL, @pAlmacen, @pUsuario, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = insertaPalletsPickeo.Opcion },
                new SqlParameter{ParameterName = "@pPL", Value = insertaPalletsPickeo.PL.Trim() },
                new SqlParameter{ParameterName = "@pAlmacen", Value = insertaPalletsPickeo.Almacen.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  insertaPalletsPickeo.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu" }  };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpPost, Route("CierraPickList/[controller]")]
        public async Task<IActionResult> CierraPickList([FromBody] CierraPL cierraPL)
        {
            string sql = "EXECUTE sp_CierraPickList @pOpcion, @pPL, @pUsuario, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = cierraPL.Opcion },
                new SqlParameter{ParameterName = "@pPL", Value = cierraPL.PL.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  cierraPL.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu" }  };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpGet("PLPendiente/[controller]/{usuario}")]
        public async Task<IActionResult> PLPendiente(string usuario)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 108 },
                new SqlParameter{ParameterName = "@pProd",Value =  "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value = usuario.Trim() },
                new SqlParameter{ParameterName = "@pCantidad",Value =  0},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "VESU"}  };
            List<Pick_List_Num> pick_List_Num = await _dbContext.Pick_List_Num.FromSqlRaw<Pick_List_Num>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(pick_List_Num);
        }

        public async Task<IActionResult> Post([FromBody] InsertaCajasPickeo Pick_List)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                //_dbContext.Pick_List.Add(Pick_List);
                await _dbContext.SaveChangesAsync();
                return Ok(Pick_List);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<Pick_List> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Pick_List = await _dbContext.Pick_List.FindAsync(key);
            delta.Patch(Pick_List);
            _dbContext.Pick_List.Update(Pick_List);
            await _dbContext.SaveChangesAsync();
            return Ok(Pick_List);
        }

        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Pick_List = await _dbContext.Pick_List.FindAsync(key);
            _dbContext.Pick_List.Remove(Pick_List);
            await _dbContext.SaveChangesAsync();
            return Ok(Pick_List);
        }

    }
}
