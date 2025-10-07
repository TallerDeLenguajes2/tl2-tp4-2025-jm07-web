using System.Text.Json;
using tl2_tp4_2025_jm07_web.Models;

namespace tl2_tp4_2025_jm07_web.AccesoADatos;

public class AccesoADatosCadeteria
{
    private const string rutaCadeteria = "Data/Cadeteria.json";

    public Cadeteria Obtener()
    {
        Cadeteria cad;
        
        if (File.Exists(rutaCadeteria))
        {
            string jsonCadeteria = File.ReadAllText(rutaCadeteria);
            cad = JsonSerializer.Deserialize<Cadeteria>(jsonCadeteria)!;
        }
        else
        {
            cad = new Cadeteria("Nombre Cadeteria", "000-000-000");
        }

        return cad;
    }
}