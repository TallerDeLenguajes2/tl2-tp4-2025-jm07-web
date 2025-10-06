namespace tl2_tp4_2025_jm07_web.Models;

public class InformeCadeteria
{
    public int TotalEnvios { get; }
    public float TotalGanancia { get; }
    public float TotalPromedio { get; }
    public List<InformeCadete> ListaInformeCadetes { get; }

    public InformeCadeteria(int totalEnvios, float totalGanancia, float totalPromedio, List<InformeCadete> listaInformeCadetes)
    {
        TotalEnvios = totalEnvios;
        TotalGanancia = totalGanancia;
        TotalPromedio = totalPromedio;
        ListaInformeCadetes = listaInformeCadetes;
    }
}