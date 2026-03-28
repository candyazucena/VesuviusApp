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
    public class Inv_Prod_CajasController : ODataController
    {
        private AppDbContext _dbContext;

        public Inv_Prod_CajasController(AppDbContext dbContext)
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

        [HttpGet("CajasInventario/[controller]/{opcion}/{orden}/{usuario}/{ubicacion}/{TipoOrden}")]
        public async Task<IActionResult> CargarCajas(int opcion, string orden, string usuario, string ubicacion, string TipoOrden)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  usuario.Trim() },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ubicacion.Trim() },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  TipoOrden.Trim() },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<Cons_Inv_Prod_Cajas> Inv_Prod_Cajas = await _dbContext.Cons_Inv_Prod_Cajas.FromSqlRaw<Cons_Inv_Prod_Cajas>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Inv_Prod_Cajas);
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
                new SqlParameter{ParameterName = "@pFecEmbExp",Value =  insertaCajas.FechaExp },
                new SqlParameter{ParameterName = "@pUSUARIO",Value =  insertaCajas.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pFolio", Value = insertaCajas.folio},
                new SqlParameter{ParameterName = "@pKeysCajas",Value =  insertaCajas.KeysCajas.Trim()},
                new SqlParameter{ParameterName = "@pIdCliente", Value = insertaCajas.Cliente.Trim()}  };
            List<Error> InvProdCajasErrorIns = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(InvProdCajasErrorIns);
        }

        [HttpGet("CajasPendientesEnPallet/[controller]/{orden}/{usuario}/{ubicacion}/{cliente}")]        
        public async Task<IActionResult> CajasPendientesEnPallet(string orden, string usuario, string ubicacion, string cliente)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 9 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  usuario.Trim() },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ubicacion.Trim() },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = cliente.Trim()}  };
            List<CajaPallet> CajaPallet = await _dbContext.CajaPallet.FromSqlRaw<CajaPallet>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(CajaPallet);
        }

        [HttpPost, Route("InsertaPallets/[controller]")]
        public async Task<IActionResult> InsertaPallets([FromBody] InsertaPallet insertaPallet)
        {
            string sql = "EXECUTE sp_InsertaPallets @pOC_NUM ,@pUbicacion ,@pAlmacen ,@pUsuario ,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOC_NUM", Value = insertaPallet.orden.Trim() },
                new SqlParameter{ParameterName = "@pUbicacion", Value = insertaPallet.ubicacion.Trim() },
                new SqlParameter{ParameterName = "@pAlmacen", Value = insertaPallet.Almacen.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  insertaPallet.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdCliente", Value = insertaPallet.Cliente.Trim() }  };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpPost, Route("InsertaPalletsEtiqueta/[controller]")]
        public async Task<IActionResult> InsertaPalletsEtiqueta([FromBody] InsertaPalletsEtiqueta insertaPalletsEtiqueta)
        {
            string sql = "EXECUTE sp_InsertaPalletsEtiquetas @pOpcion, @pOC_NUM, @pNum_Pallet, @pUsuario, @pCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 1 },
                new SqlParameter{ParameterName = "@pOC_NUM", Value = insertaPalletsEtiqueta.orden.Trim() },
                new SqlParameter{ParameterName = "@pNum_Pallet", Value = insertaPalletsEtiqueta.Num_Pallet },
                new SqlParameter{ParameterName = "@pUsuario",Value =  insertaPalletsEtiqueta.Usuario.Trim() },
                new SqlParameter{ParameterName = "@pIdCliente", Value = insertaPalletsEtiqueta.Cliente.Trim() }  };
            List<Error> Error = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Error);
        }

        [HttpGet("CuentaCajas/[controller]/{orden}")]
        public async Task<IActionResult> CuentaCajas(string orden)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 10 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = orden.Trim() },
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<CuentaCajas> CuentaCajas = await _dbContext.CuentaCajas.FromSqlRaw<CuentaCajas>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(CuentaCajas);
        }

        [HttpGet("ConsultaLote2/[controller]/{Fecha}")]
        public async Task<IActionResult> ConsultaLote2(string Fecha)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 109 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = Fecha.Trim()},
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value = ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value = "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<BuscaLoteProv> Inv_Prod_Cajas = await _dbContext.BuscaLoteProv.FromSqlRaw<BuscaLoteProv>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Inv_Prod_Cajas);
        }

        [HttpGet("CajasInventarioXUbi/[controller]/{ubicacion}")]
        public async Task<IActionResult> CajasInventarioXUbi(string ubicacion)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 15 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = "" },
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ubicacion.Trim() },
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = "Vesu"}  };
            List<InvProdCajasXUbi> Inv_Prod_Cajas = await _dbContext.InvProdCajasXUbi.FromSqlRaw<InvProdCajasXUbi>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Inv_Prod_Cajas);
        }

        [HttpPost, Route("CambioUbiCajaxCajaOp2/[controller]")]
        public async Task<IActionResult> CambioUbiCajaxCajaOp2([FromBody] CambiaUbiXCaja cambiaUbiXCaja)
        {
            string sql = "EXECUTE sp_CambioUbiCajaxCaja  @pOpcion, @pProducto, @pLoteNitto, @pLoteProv, @pCantidad, " +
                "@pUbiOrigen, @pUbiDestino, @pRazon, @pRef, @pUSUARIO, @pIdKey, @pArrayUbicacion, @pId_Cliente";
         
            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = cambiaUbiXCaja.Opcion },
                new SqlParameter{ParameterName = "@pProducto", Value = cambiaUbiXCaja.Producto.Trim() },
                new SqlParameter{ParameterName = "@pLoteNitto", Value = cambiaUbiXCaja.LoteNitto.Trim() },               
                new SqlParameter{ParameterName = "@pLoteProv", Value = cambiaUbiXCaja.LoteProv.Trim()},
                new SqlParameter{ParameterName = "@pCantidad",Value =  cambiaUbiXCaja.Cantidad},
                new SqlParameter{ParameterName = "@pUbiOrigen",Value =  cambiaUbiXCaja.UbiOrigen.Trim() },
                new SqlParameter{ParameterName = "@pUbiDestino",Value =  cambiaUbiXCaja.UbiDestino.Trim() },
                new SqlParameter{ParameterName = "@pRazon", Value = cambiaUbiXCaja.Razon},
                new SqlParameter{ParameterName = "@pRef",Value =  cambiaUbiXCaja.Ref.Trim()},
                new SqlParameter{ParameterName = "@pUSUARIO",Value =  cambiaUbiXCaja.Usuario.Trim()},
                new SqlParameter{ParameterName = "@pIdKey",Value =  cambiaUbiXCaja.IdKey.Trim()},
                new SqlParameter{ParameterName = "@pArrayUbicacion",Value =  cambiaUbiXCaja.ArrayUbicacion.Trim()},
                new SqlParameter{ParameterName = "@pId_Cliente", Value = cambiaUbiXCaja.Cliente.Trim()}  };
            List<Error> CambiaUbiErrorCaja = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(CambiaUbiErrorCaja);
        }

        [HttpPost, Route("CambioUbiCajaxCajaOp1/[controller]")]
        public async Task<IActionResult> CambioUbiCajaxCajaOp1([FromBody] CambiaUbiXCaja cambiaUbiXCaja)
        {
            string sql = "EXECUTE sp_CambioUbiCajaxCaja  @pOpcion, @pProducto, @pLoteNitto, @pLoteProv, @pCantidad, " +
                "@pUbiOrigen, @pUbiDestino, @pRazon, @pRef, @pUSUARIO, @pIdKey, @pArrayUbicacion, @pId_Cliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = cambiaUbiXCaja.Opcion },
                new SqlParameter{ParameterName = "@pProducto", Value = cambiaUbiXCaja.Producto.Trim() },
                new SqlParameter{ParameterName = "@pLoteNitto", Value = cambiaUbiXCaja.LoteNitto.Trim() },
                new SqlParameter{ParameterName = "@pLoteProv", Value = cambiaUbiXCaja.LoteProv.Trim()},
                new SqlParameter{ParameterName = "@pCantidad",Value =  cambiaUbiXCaja.Cantidad},
                new SqlParameter{ParameterName = "@pUbiOrigen",Value =  cambiaUbiXCaja.UbiOrigen.Trim() },
                new SqlParameter{ParameterName = "@pUbiDestino",Value =  cambiaUbiXCaja.UbiDestino.Trim() },
                new SqlParameter{ParameterName = "@pRazon", Value = cambiaUbiXCaja.Razon},
                new SqlParameter{ParameterName = "@pRef",Value =  cambiaUbiXCaja.Ref.Trim()},
                new SqlParameter{ParameterName = "@pUSUARIO",Value =  cambiaUbiXCaja.Usuario.Trim()},
                new SqlParameter{ParameterName = "@pIdKey",Value =  cambiaUbiXCaja.IdKey.Trim()},
                new SqlParameter{ParameterName = "@pArrayUbicacion",Value =  cambiaUbiXCaja.ArrayUbicacion.Trim()},
                new SqlParameter{ParameterName = "@pId_Cliente", Value = cambiaUbiXCaja.Cliente.Trim()}  };
            List<ErrorPL> CambiaUbiErrorCaja = await _dbContext.ErrorPL.FromSqlRaw<ErrorPL>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(CambiaUbiErrorCaja);
        }

        public async Task<IActionResult> Post([FromBody] Inv_Prod_Cajas Inv_Prod_Cajas)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                _dbContext.Inv_Prod_Cajas.Add(Inv_Prod_Cajas);
                await _dbContext.SaveChangesAsync();
                return Ok(Inv_Prod_Cajas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        public async Task<IActionResult> Patch(Guid key, [FromBody] Delta<Inv_Prod_Cajas> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Inv_Prod_Cajas = await _dbContext.Inv_Prod_Cajas.FindAsync(key);
            delta.Patch(Inv_Prod_Cajas);
            _dbContext.Inv_Prod_Cajas.Update(Inv_Prod_Cajas);
            await _dbContext.SaveChangesAsync();
            return Ok(Inv_Prod_Cajas);
        }

        public async Task<IActionResult> Delete(Guid key)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Inv_Prod_Cajas = await _dbContext.Inv_Prod_Cajas.FindAsync(key);
            _dbContext.Inv_Prod_Cajas.Remove(Inv_Prod_Cajas);
            await _dbContext.SaveChangesAsync();
            return Ok(Inv_Prod_Cajas);
        }


        [HttpGet("ReversaTarima/[controller]/{key}/{Usuario}")]
        public async Task<IActionResult> ReversaTarima(Guid key, string Usuario)
        {
            string sql = "EXECUTE sp_CancelaCajaPickeo  @pIdKey, @pUSUARIO";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters                    
                new SqlParameter{ParameterName = "@pIdKey",Value =  key},
                new SqlParameter{ParameterName = "@pUSUARIO",Value =  Usuario.Trim() } };
            List<Error> ErrorReversa = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(ErrorReversa);
        }

        
        [HttpGet("EmbarcaTarima/[controller]/{key}/{Usuario}")]
        public async Task<IActionResult> EmbarcaTarima(Guid key, string Usuario)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                      ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

                List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = 117 },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value =  Usuario },
                new SqlParameter{ParameterName = "@pCantidad",Value =  ""},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = "" },
                new SqlParameter{ParameterName = "@pLote1",Value = ""},
                new SqlParameter{ParameterName = "@pLote2", Value = ""},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  key},
                new SqlParameter{ParameterName = "@pTipoOrden",Value = "" },
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
                List<Error> Inv_Prod_Cajas = await _dbContext.Error.FromSqlRaw<Error>(sql, parms.ToArray()).ToListAsync();
                await _dbContext.SaveChangesAsync();
                return Ok(Inv_Prod_Cajas);
            }        

        [HttpGet("TarimaEnInventario/[controller]/{opcion}/{LotSerial}/{Cantidad}")]
        public async Task<IActionResult> TarimaEnInventario(int opcion, string LotSerial, int Cantidad)
        {
            string sql = "EXECUTE sp_Consultas  @pOpcion,@pProd,@OC_NUM,@pUsuario,@pCantidad,@pLinea,@pUbicacion" +
                                                  ",@pLote1,@pLote2,@pROW_ID,@pTipoOrden,@pIdCliente";

            List<SqlParameter> parms = new List<SqlParameter>
        {       // Create parameters    
                new SqlParameter{ParameterName = "@pOpcion", Value = opcion },
                new SqlParameter{ParameterName = "@pProd",Value = "" },
                new SqlParameter{ParameterName = "@OC_NUM", Value = ""},
                new SqlParameter{ParameterName = "@pUsuario",Value =  "" },
                new SqlParameter{ParameterName = "@pCantidad",Value =  Convert.ToInt32(Cantidad)},
                new SqlParameter{ParameterName = "@pLinea", Value = ""},
                new SqlParameter{ParameterName = "@pUbicacion", Value = ""},
                new SqlParameter{ParameterName = "@pLote1",Value =  ""},
                new SqlParameter{ParameterName = "@pLote2", Value = LotSerial},
                new SqlParameter{ParameterName = "@pROW_ID",Value =  ""},
                new SqlParameter{ParameterName = "@pTipoOrden",Value =  ""},
                new SqlParameter{ParameterName = "@pIdCliente", Value = ""}  };
            List<Inv_Prod_Cajas> Llave = await _dbContext.Inv_Prod_Cajas.FromSqlRaw<Inv_Prod_Cajas>(sql, parms.ToArray()).ToListAsync();
            await _dbContext.SaveChangesAsync();
            return Ok(Llave);
        }

        

    }
}
