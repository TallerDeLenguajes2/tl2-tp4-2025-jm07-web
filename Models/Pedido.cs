namespace tl2_tp4_2025_jm07_web.Models;

/*  Pendiente = 0
    EnCamino = 1
    Entregado = 2
    Cancelado = 3
*/
public class Pedido
{
    public int Numero { get; set; }
    public string? Observacion { get; set; }
    public Cliente Cliente { get; set; }
    public int Estado { get; set; }
    public Cadete? CadeteAsignado { get; set; }

    // Constructor vacío requerido por el deserializador
    public Pedido() { }

    public Pedido(Pedido p)
    {
        Numero = p.Numero;
        Observacion = p.Observacion;
        Cliente = p.Cliente;
        Estado = p.Estado;
        CadeteAsignado = p.CadeteAsignado;
    }
}