using System;
using System.Collections.Generic;
using System.Linq;

namespace tl2_tp4_2025_jm07_web.Models;

public class Cadeteria
{
    public string? Nombre { get; }
    public string Telefono { get; }
    public List<Cadete> ListadoCadetes { get; set; }
    public List<Pedido> ListadoPedidos { get; set; }

    public Cadeteria(string nombre, string telefono)
    {
        Nombre = nombre;
        Telefono = telefono;
        ListadoCadetes = new List<Cadete>();
        ListadoPedidos = new List<Pedido>();
    }

    //Métodos
    public Pedido DarDeAltaPedido(Pedido p)
    {
        var ped = new Pedido(p);
        ListadoPedidos.Add(ped);
        AccesoADatosJSON.GuardarPedidos(ListadoPedidos);
        return ped;
    }

    public bool AsignarCadeteAPedido(int idCadete, int idPedido)
    {
        var cad = ListadoCadetes.FirstOrDefault(x => x.Id == idCadete);
        var ped = ListadoPedidos.FirstOrDefault(x => x.Numero == idPedido);

        if (cad == null || ped == null)
        {
            return false;
        }

        ped.CadeteAsignado = cad;
        if (ped.Estado == 0) //estado igual a Pendiente
        {
            ped.Estado = 1; //Estado igual a En Camino
        }

        AccesoADatosJSON.GuardarPedidos(ListadoPedidos);

        return true;
    }

    public bool CambiarEstadoPedido(int idPedido, int nuevoEstado)
    {
        var ped = ListadoPedidos.FirstOrDefault(x => x.Numero == idPedido);
        if (ped == null)
        {
            return false;
        }

        if (ped.Estado != 3 && ped.Estado != 2) //Distinto de Cancelado y Entregado
        {
            ped.Estado = nuevoEstado;
            AccesoADatosJSON.GuardarPedidos(ListadoPedidos);
            return true;
        }
        return false;
    }

    public double JornalACobrar(int idCadete)
    {
        int cantPedidos = ListadoPedidos.Count(p => p.CadeteAsignado != null
                        && p.CadeteAsignado.Id == idCadete
                        && p.Estado == 2); //Pedido Entregado

        return cantPedidos * 500.00;
    }

    public void AgregarCadete(int idCad, string nombCad, string dirCad, string telCad)
    {
        var c = new Cadete(idCad, nombCad, dirCad, telCad);
        if (!ListadoCadetes.Any(x => x.Id == c.Id))
        {
            ListadoCadetes.Add(c);
        }
    }

    public bool EliminarCadete(int Id)
    {
        var c = ListadoCadetes.FirstOrDefault(x => x.Id == Id);
        if (c == null)
        {
            return false;
        }
        ListadoCadetes.Remove(c);
        return true;
    }

    public bool ReasignarPedido(int numeroPedido, int idCadDestino)
    {
        var ped = ListadoPedidos.FirstOrDefault(p => p.Numero == numeroPedido);
        var cadDestino = ListadoCadetes.FirstOrDefault(c => c.Id == idCadDestino);

        if (ped == null || cadDestino == null || ped.Estado == 2 || ped.Estado == 3)
        {
            return false;
        }

        ped.CadeteAsignado = cadDestino;
        ped.Estado = 1; //En Camino

        AccesoADatosJSON.GuardarPedidos(ListadoPedidos);

        return true;
    }

    //Informe
    public InformeCadete GenerarInformeCadete(Cadete cadete)
    {
        int cantEnvios = ListadoPedidos.Count(p => p.CadeteAsignado != null && p.CadeteAsignado.Id == cadete.Id && p.Estado == 2);
        float jornal = (float)JornalACobrar(cadete.Id);
        return new InformeCadete(cadete.Id, cadete.Nombre, cantEnvios, jornal);
    }
    public InformeCadeteria GenerarInformeCadeteria()
    {
        List<InformeCadete> informes = new List<InformeCadete>();

        foreach (var cadete in ListadoCadetes)
        {
            informes.Add(GenerarInformeCadete(cadete));
        }

        int totalEnvios = informes.Sum(i => i.CantEnvios);
        float totalGanancia = informes.Sum(i => i.Jornal);
        float promedio = ListadoCadetes.Count > 0 ? (float)Math.Round((double)totalEnvios / ListadoCadetes.Count, 2) : 0;

        return new InformeCadeteria(totalEnvios, totalGanancia, promedio, informes);
    } 
}