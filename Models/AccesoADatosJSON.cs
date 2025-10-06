using System.Text.Json;

namespace tl2_tp4_2025_jm07_web.Models;

public static class AccesoADatosJSON
{
    private static string rutaCadeteriaJSON = "Data/Cadeteria.json";
    private static string rutaCadetesJSON = "Data/Cadetes.json";
    private static string rutaPedidosJSON = "Data/Pedidos.json";

    public static Cadeteria CargarCadeteria()
    {
        Cadeteria cad;

        //Cargar datos ganerales de cadeteria
        if (File.Exists(rutaCadeteriaJSON))
        {
            string jsonCadeteria = File.ReadAllText(rutaCadeteriaJSON);
            cad = JsonSerializer.Deserialize<Cadeteria>(jsonCadeteria)!;
        }
        else
        {
            cad = new Cadeteria("Nombre Cadeteria", "000-000-000");
        }

        //Cargar cadetes
        if (File.Exists(rutaCadetesJSON))
        {
            string jsonCadetes = File.ReadAllText(rutaCadetesJSON);
            cad.ListadoCadetes = JsonSerializer.Deserialize<List<Cadete>>(jsonCadetes)!;
        }

        //Cargar pedidos
        if (File.Exists(rutaPedidosJSON))
        {
            string jsonPedidos = File.ReadAllText(rutaPedidosJSON);
            cad.ListadoPedidos = JsonSerializer.Deserialize<List<Pedido>>(jsonPedidos)!;
        }

        return cad;
    }

    public static void GuardarPedidos(List<Pedido> pedidos)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(pedidos, options);
        File.WriteAllText(rutaPedidosJSON, json);
    }
}