using System;
using System.Collections.Generic;
using System.Web.Http;
using WebAPI_StockManager.Data;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Controllers
{
    [RoutePrefix("api/MovimientoInventario")]
    [Authorize]
    public class MovimientoInventarioController : ApiController
    {
        // GET: api/MovimientoInventario/listar
        [HttpGet]
        [Route("listarMovimientos")]
        public List<MovimientoInventarioConsulta> ObtenerMovimientos()
        {
            return MovimientoInventarioData.ListarMovimientos();
        }

        // POST: api/MovimientoInventario/añadir
        [HttpPost]
        [Route("insertarMovimiento")]
        public IHttpActionResult RegistrarMovimiento([FromBody] MovimientoInventarioRequest nMovimiento)
        {
            if (nMovimiento == null)
                return BadRequest("El movimiento no puede ser nulo.");

            try
            {
                MovimientoInventarioData.InsertarMovimiento(nMovimiento);
                return Ok("Movimiento realizado correctamente");
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                if (ex.Message.Contains("Stock insuficiente"))
                    return BadRequest("Stock insuficiente para realizar el movimiento");

                return InternalServerError(ex);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}