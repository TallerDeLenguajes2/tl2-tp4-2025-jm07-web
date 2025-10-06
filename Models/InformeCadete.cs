namespace tl2_tp4_2025_jm07_web.Models;

public class InformeCadete
{
    public int CadeteId { get; set; }
    public string? CadeteNombre { get; set; }
    public int CantEnvios { get; }
    public float Jornal { get; }

    public InformeCadete(int id, string? nombre, int cantEnvios, float jornal)
    {
        CadeteId = id;
        CadeteNombre = nombre;
        CantEnvios = cantEnvios;
        Jornal = jornal;
    }
}