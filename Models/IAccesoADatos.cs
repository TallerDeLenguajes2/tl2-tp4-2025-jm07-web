namespace tl2_tp4_2025_jm07_web.Models;
public interface IAccesoADatos
{
    Cadeteria CargarCadeteria(string archivo);
    void CargarCadetes(string archivo, Cadeteria cadeteria);
}