namespace tl2_tp4_2025_jm07_web.Models;

public class Cliente
{
    public string Nombre { get; set; }
    public string Direccion { get; set; }
    public string Telefono { get; set; }
    public string? DatosReferenciaDireccion { get; set; }

    public Cliente() { }
    public Cliente(string nombre, string direccion, string telefono, string datosReferenciaDireccion)
    {
        Nombre = nombre;
        Direccion = direccion;
        Telefono = telefono;
        DatosReferenciaDireccion = datosReferenciaDireccion;
    }
    public string VerDireccion()
    {
        return $"{Direccion} ({DatosReferenciaDireccion})";
    }

    public string MostrarNombre()
    {
        return Nombre;
    }

    public string MostrarTel()
    {
        return Telefono;
    }
}