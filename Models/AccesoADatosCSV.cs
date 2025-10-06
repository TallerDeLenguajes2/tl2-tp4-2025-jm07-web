using System.IO;

namespace tl2_tp4_2025_jm07_web.Models;

static public class AccesoADatosCSV 
{
    static public Cadeteria CargarCadeteria(string archivo)
    {
        var lineas = File.ReadAllLines(archivo);
        var datos = lineas[0].Split(',');
        return new Cadeteria(datos[0].Trim(), datos[1].Trim());
    }

    static public void CargarCadetes(string archivo, Cadeteria cadeteria)
    {
        var lineas = File.ReadAllLines(archivo);
        foreach (var linea in lineas)
        {
            var datos = linea.Split(',');
            Cadete c = new Cadete(int.Parse(datos[0]), datos[1].Trim(), datos[2].Trim(), datos[3].Trim());
            cadeteria.AgregarCadete(c.Id, c.Nombre, c.Direccion, c.Telefono);
        }
    }
}