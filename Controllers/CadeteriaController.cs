using Microsoft.AspNetCore.Mvc;
using tl2_tp4_2025_jm07_web.Models;

namespace tl2_tp4_2025_jm07_web.Controllers;

[ApiController]
[Route("[controller]")]
public class CadeteriaController : ControllerBase
{
    private static Cadeteria? Cad;
    public CadeteriaController()
    {
        if (Cad == null)
        {
            Cad = AccesoADatosJSON.CargarCadeteria();
        }
        //Constructor de la clase
    }

    [HttpGet("Pedidos")]
    public IActionResult GetPedidos()
    {
        var pedidos = Cad.ListadoPedidos;
        return Ok(pedidos);
    }

    [HttpGet("Cadetes")]
    public IActionResult GetCadetes()
    {
        var cadetes = Cad.ListadoCadetes;
        return Ok(cadetes);
    }

    [HttpGet("Informe")]
    public IActionResult GetInforme()
    {
        var informe = Cad.GenerarInformeCadeteria();
        return Ok(informe);
    }

    [HttpPost]
    public IActionResult AgregarPedido([FromBody] Pedido pedido)
    {
        if (pedido == null)
        {
            return BadRequest("El pedido no puede ser nulo.");
        }
        var nuevoPedido = Cad.DarDeAltaPedido(pedido);
        return Created();
    }

    [HttpPut("AsignarPedido")]
    public IActionResult AsignarPedido(int idPedido, int idCadete)
    {
        var asignacion = Cad.AsignarCadeteAPedido(idCadete, idPedido);

        if (!asignacion)
        {
            return NotFound("No se pudo asignar el cadete o el pedido no existe.");
        }
            
        return Ok();
    }

    [HttpPut("CambiarEstadoPedido")]
    public IActionResult CambiarEstadoPedido(int idPedido, int NuevoEstado)
    {
        var cambioEstado = Cad.CambiarEstadoPedido(idPedido, NuevoEstado);

        if (!cambioEstado)
        {
            return NotFound($"No se encontró el pedido con ID {idPedido} o ya no puede cambiar de estado.");
        }

        return Ok();
    }

    [HttpPut("CambiarCadetePedido")]
    public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
    {
        var cambioCadete = Cad.ReasignarPedido(idPedido, idNuevoCadete);

        if (!cambioCadete)
        {
            return NotFound("No se pudo reasignar el pedido.");
        }
            
        return Ok();
    }

}