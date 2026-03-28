using Microsoft.AspNet.OData;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Data;
using System.Threading.Tasks;
using System;
using VesuviusApp.Server.Data;
using VesuviusApp.Shared.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VesuviusApp.Client.Pages.Operations;
using System.Linq;
using LanguageExt.ClassInstances;
using MudBlazor;

namespace VesuviusApp.Server.Controllers
{
    public class EjecutaCCController : ODataController
    {
        private AppDbContext _dbContext;

        public EjecutaCCController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_dbContext.Inv_Prod_Cajas);
        }

        [EnableQuery]
        public IActionResult Get(Guid key)
        {
            return Ok(_dbContext.Inv_Prod_Cajas.Find(key));
        }

        [HttpGet("Conteos/[controller]/{usuario}")]
        public async Task<IActionResult> Conteos(string usuario)
        {
            string sql = "EXECUTE sp_ApliConteoCiclico @pOpcion, @pConteoID, @pUsuarioID, @pProducto, @pLote,@pLote1,@pUbicacion, @pCantidad, @pTipoId, @pProductoBase, @pLoteBase, @pUbicacionBase, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 1 },
                new SqlParameter{ParameterName = "@pConteoID",Value = 0 },
                new SqlParameter{ParameterName = "@pUsuarioID",Value =  usuario.Trim() },
                new SqlParameter{ParameterName = "@pProducto",Value =  ""},
                new SqlParameter{ParameterName = "@pLote", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacion",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  0},
                new SqlParameter{ParameterName = "@pTipoId",Value =  0},
                new SqlParameter{ParameterName = "@pProductoBase",Value =  ""},
                new SqlParameter{ParameterName = "@pLoteBase",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacionBase",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<ValidaConteoCiclico> conteos_ciclicos = await _dbContext.ValidaConteoCiclico.FromSqlRaw(sql, parms.ToArray()).ToListAsync(); //TO-DO
            await _dbContext.SaveChangesAsync();
            return Ok(conteos_ciclicos);
            //return Ok();
        }


        [HttpGet("Tarea/[controller]/{numTarea}/{tipo}/{usuario}")]
        public async Task<IActionResult> GetDetalleTarea(int numTarea, int tipo, string usuario)
        {
            string sql = "EXECUTE sp_ApliConteoCiclico @pOpcion, @pConteoID, @pUsuarioID, @pProducto, @pLote,@pLote1,@pUbicacion, @pCantidad, @pTipoId, @pProductoBase, @pLoteBase, @pUbicacionBase, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 15 },
                new SqlParameter{ParameterName = "@pConteoID",Value = numTarea },
                new SqlParameter{ParameterName = "@pUsuarioID",Value =  usuario.Trim() },
                new SqlParameter{ParameterName = "@pProducto",Value =  ""},
                new SqlParameter{ParameterName = "@pLote", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacion",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoId",Value =  tipo},
                new SqlParameter{ParameterName = "@pProductoBase",Value =  ""},
                new SqlParameter{ParameterName = "@pLoteBase",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacionBase",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<TareaCC> TareaCC = await _dbContext.TareaCC.FromSqlRaw(sql, parms.ToArray()).ToListAsync(); //TO-DO
            await _dbContext.SaveChangesAsync();
            return Ok(TareaCC);
            //return Ok();
        }

        [HttpGet("DetalleConteoPaquete/[controller]/{conteoId}/{ubicacion}/{producto}/{lote}/{tipo}")]
        public async Task<IActionResult> GetDetalleConteoPaquete(int conteoId, string ubicacion, string producto, string lote, int tipo)
        {
            string sql = "EXECUTE sp_ApliConteoCiclico @pOpcion, @pConteoID, @pUsuarioID, @pProducto, @pLote,@pLote1,@pUbicacion, @pCantidad, @pTipoId, @pProductoBase, @pLoteBase, @pUbicacionBase, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 13 },
                new SqlParameter{ParameterName = "@pConteoID",Value = conteoId },
                new SqlParameter{ParameterName = "@pUsuarioID",Value =  "" },
                new SqlParameter{ParameterName = "@pProducto",Value =  ""},
                new SqlParameter{ParameterName = "@pLote", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacion",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoId",Value =  tipo},
                new SqlParameter{ParameterName = "@pProductoBase",Value =  producto},
                new SqlParameter{ParameterName = "@pLoteBase",Value =  lote},
                new SqlParameter{ParameterName = "@pUbicacionBase",Value =  ubicacion},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<ConteoPaquete> ConteoPaqueteList = await _dbContext.ConteoPaquete.FromSqlRaw(sql, parms.ToArray())?.ToListAsync(); //TO-DO
            //ConteoPaquete ConteoPaquete = ConteoPaqueteList == null ? null: ConteoPaqueteList.FirstOrDefault();
            await _dbContext.SaveChangesAsync();
            return Ok(ConteoPaqueteList);
            //return Ok();
        }


        [HttpPost, Route("Contar/[controller]")]
        public async Task<IActionResult> InsertaConteo([FromBody] InsertaConteoPaquete InsertaConteo)
        {
            string sql = "EXECUTE sp_ApliConteoCiclico @pOpcion, @pConteoID, @pUsuarioID, @pProducto, @pLote,@pLote1,@pUbicacion, @pCantidad, @pTipoId, @pProductoBase, @pLoteBase, @pUbicacionBase, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 5 },
                new SqlParameter{ParameterName = "@pConteoID",Value = InsertaConteo.ConteoID },
                new SqlParameter{ParameterName = "@pUsuarioID",Value =  InsertaConteo.Usuario },
                new SqlParameter{ParameterName = "@pProducto",Value =  InsertaConteo.Producto},
                new SqlParameter{ParameterName = "@pLote", Value = InsertaConteo.Lote},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacion",Value =  InsertaConteo.Ubicacion},
                new SqlParameter{ParameterName = "@pCantidad",Value =  InsertaConteo.Cantidad},
                new SqlParameter{ParameterName = "@pTipoId",Value =  InsertaConteo.Tipo},
                new SqlParameter{ParameterName = "@pProductoBase",Value =  InsertaConteo.Producto},
                new SqlParameter{ParameterName = "@pLoteBase",Value =  InsertaConteo.Lote},
                new SqlParameter{ParameterName = "@pUbicacionBase",Value =  InsertaConteo.Ubicacion},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<ErrorCC> Error = await _dbContext.ErrorCC.FromSqlRaw(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpPost, Route("ValidarConteo/[controller]")]
        public async Task<IActionResult> ValidarInsertaConteo([FromBody] InsertaConteoPaquete InsertaConteo)
        {
            string sql = "EXECUTE sp_ApliConteoCiclico @pOpcion, @pConteoID, @pUsuarioID, @pProducto, @pLote,@pLote1,@pUbicacion, @pCantidad, @pTipoId, @pProductoBase, @pLoteBase, @pUbicacionBase, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 4 },
                new SqlParameter{ParameterName = "@pConteoID", Value = InsertaConteo.ConteoID },
                new SqlParameter{ParameterName = "@pUsuarioID", Value = ""},
                new SqlParameter{ParameterName = "@pProducto",Value =  InsertaConteo.Producto.Trim()},
                new SqlParameter{ParameterName = "@pLote", Value = InsertaConteo.Lote.Trim()},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacion",Value =  InsertaConteo.Ubicacion.Trim()},
                new SqlParameter{ParameterName = "@pCantidad",Value = ""},
                new SqlParameter{ParameterName = "@pTipoId",Value =  InsertaConteo.Tipo},
                new SqlParameter{ParameterName = "@pProductoBase",Value =  InsertaConteo.Producto.Trim()},
                new SqlParameter{ParameterName = "@pLoteBase",Value =  InsertaConteo.Lote.Trim()},
                new SqlParameter{ParameterName = "@pUbicacionBase",Value =  InsertaConteo.Ubicacion.Trim()},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };

            List<ErrorCC> Error = await _dbContext.ErrorCC.FromSqlRaw(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }


        [HttpPost, Route("CerrarTarea/[controller]")]
        public async Task<IActionResult> CerrarTarea([FromBody] InsertaConteoPaquete InsertaConteo)
        {
            string sql = "EXECUTE sp_ApliConteoCiclico @pOpcion, @pConteoID, @pUsuarioID, @pProducto, @pLote,@pLote1,@pUbicacion, @pCantidad, @pTipoId, @pProductoBase, @pLoteBase, @pUbicacionBase, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 7 },
                new SqlParameter{ParameterName = "@pConteoID",Value = InsertaConteo.ConteoID },
                new SqlParameter{ParameterName = "@pUsuarioID",Value =  InsertaConteo.Usuario },
                new SqlParameter{ParameterName = "@pProducto",Value =  InsertaConteo.Producto},
                new SqlParameter{ParameterName = "@pLote", Value = InsertaConteo.Lote},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacion",Value =  InsertaConteo.Ubicacion},
                new SqlParameter{ParameterName = "@pCantidad",Value =  InsertaConteo.Cantidad},
                new SqlParameter{ParameterName = "@pTipoId",Value =  InsertaConteo.Tipo},
                new SqlParameter{ParameterName = "@pProductoBase",Value =  InsertaConteo.Producto},
                new SqlParameter{ParameterName = "@pLoteBase",Value =  InsertaConteo.Lote},
                new SqlParameter{ParameterName = "@pUbicacionBase",Value =  InsertaConteo.Ubicacion},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<ErrorCC> Error = await _dbContext.ErrorCC.FromSqlRaw(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpPost, Route("ValidarCerrarTarea/[controller]/usuario")]
        public async Task<IActionResult> ValidarCerrarTarea([FromBody] InsertaConteoPaquete InsertaConteo, string usuario)
        {
            string sql = "EXECUTE sp_ApliConteoCiclico @pOpcion, @pConteoID, @pUsuarioID, @pProducto, @pLote,@pLote1,@pUbicacion, @pCantidad, @pTipoId, @pProductoBase, @pLoteBase, @pUbicacionBase, @pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 6 },
                new SqlParameter{ParameterName = "@pConteoID", Value = InsertaConteo.ConteoID },
                new SqlParameter{ParameterName = "@pUsuarioID", Value = usuario},
                new SqlParameter{ParameterName = "@pProducto",Value = ""},
                new SqlParameter{ParameterName = "@pLote", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pUbicacion",Value =  ""},
                new SqlParameter{ParameterName = "@pCantidad",Value = ""},
                new SqlParameter{ParameterName = "@pTipoId",Value =  InsertaConteo.Tipo},
                new SqlParameter{ParameterName = "@pProductoBase",Value =  InsertaConteo.Producto.Trim()},
                new SqlParameter{ParameterName = "@pLoteBase",Value =  InsertaConteo.Lote.Trim()},
                new SqlParameter{ParameterName = "@pUbicacionBase",Value =  InsertaConteo.Ubicacion.Trim()},
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };

            List<ErrorCC> Error = await _dbContext.ErrorCC.FromSqlRaw(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }
    }
}
