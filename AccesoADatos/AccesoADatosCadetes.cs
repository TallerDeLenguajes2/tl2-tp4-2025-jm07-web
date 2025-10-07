using System.Text.Json;
using tl2_tp4_2025_jm07_web.Models;

namespace tl2_tp4_2025_jm07_web.AccesoADatos;

public class AccesoADatosCadetes
{
    private const string rutaCadetes = "Data/Cadetes.json";

    public List<Cadete> Obtener()
    {
        if (File.Exists(rutaCadetes))
        {
            string jsonCadetes = File.ReadAllText(rutaCadetes);
            return JsonSerializer.Deserialize<List<Cadete>>(jsonCadetes)!;
        }

        return new List<Cadete>();
    }
}