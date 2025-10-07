using System.Text.Json;
using tl2_tp4_2025_jm07_web.Models;

namespace tl2_tp4_2025_jm07_web.AccesoADatos;

public class AccesoADatosPedidos
{
    private const string rutaPedidos = "Data/Pedidos.json";
    public List<Pedido> Obtener()
    {
        if (File.Exists(rutaPedidos))
        {
            string jsonPedidos = File.ReadAllText(rutaPedidos);
            return JsonSerializer.Deserialize<List<Pedido>>(jsonPedidos)!;
        }

        return new List<Pedido>();
    }
    public void Guardar(List<Pedido> pedidos)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(pedidos, options);
        File.WriteAllText(rutaPedidos, json);
    }
}