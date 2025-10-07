using Microsoft.AspNetCore.Mvc;
using tl2_tp4_2025_jm07_web.Models;
using tl2_tp4_2025_jm07_web.AccesoADatos;

namespace tl2_tp4_2025_jm07_web.Controllers;

[ApiController]
[Route("[controller]")]
public class CadeteriaController : ControllerBase
{
    private Cadeteria cadeteria;
    private AccesoADatosCadeteria ADCadeteria;
    private AccesoADatosCadetes ADCadetes;
    private AccesoADatosPedidos ADPedidos;

    public CadeteriaController()
    {
        ADCadeteria = new AccesoADatosCadeteria();
        ADCadetes = new AccesoADatosCadetes();
        ADPedidos = new AccesoADatosPedidos();

        cadeteria = ADCadeteria.Obtener();
        cadeteria.ListadoCadetes = ADCadetes.Obtener();
        cadeteria.ListadoPedidos = ADPedidos.Obtener();
        //Constructor de la clase
    }

    [HttpGet("Pedidos")]
    public IActionResult GetPedidos()
    {
        var pedidos = cadeteria.ListadoPedidos;
        return Ok(pedidos);
    }

    [HttpGet("Cadetes")]
    public IActionResult GetCadetes()
    {
        var cadetes = cadeteria.ListadoCadetes;
        return Ok(cadetes);
    }

    [HttpGet("Informe")]
    public IActionResult GetInforme()
    {
        var informe = cadeteria.GenerarInformeCadeteria();
        return Ok(informe);
    }

    [HttpPost]
    public IActionResult AgregarPedido([FromBody] Pedido pedido)
    {
        if (pedido == null)
        {
            return BadRequest("El pedido no puede ser nulo.");
        }

        var nuevoPedido = cadeteria.DarDeAltaPedido(pedido);
        ADPedidos.Guardar(cadeteria.ListadoPedidos);
        return Created("", "Pedido dado de alta exitosamente");
    }

    [HttpPut("AsignarPedido")]
    public IActionResult AsignarPedido(int idPedido, int idCadete)
    {
        var asignacion = cadeteria.AsignarCadeteAPedido(idCadete, idPedido);

        if (!asignacion)
        {
            return NotFound("No se pudo asignar el cadete o el pedido no existe.");
        }

        ADPedidos.Guardar(cadeteria.ListadoPedidos);       
        return Ok("Pedido asignado correctamente.");
    }

    [HttpPut("CambiarEstadoPedido")]
    public IActionResult CambiarEstadoPedido(int idPedido, int NuevoEstado)
    {
        var cambioEstado = cadeteria.CambiarEstadoPedido(idPedido, NuevoEstado);

        if (!cambioEstado)
        {
            return NotFound($"No se encontró el pedido con ID {idPedido} o ya no puede cambiar de estado.");
        }

        ADPedidos.Guardar(cadeteria.ListadoPedidos);
        return Ok("Estado cambiado correctamente.");
    }

    [HttpPut("CambiarCadetePedido")]
    public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
    {
        var cambioCadete = cadeteria.ReasignarPedido(idPedido, idNuevoCadete);

        if (!cambioCadete)
        {
            return NotFound("No se pudo reasignar el pedido.");
        }
            
        ADPedidos.Guardar(cadeteria.ListadoPedidos);
        return Ok("Pedido reasignado correctamente.");
    }
}