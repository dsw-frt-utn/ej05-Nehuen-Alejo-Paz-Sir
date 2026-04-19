using Dsw2026Ej5.Domain;
/*
using System;
using System.Collections.Generic;
using System.Text;
*/
namespace Dsw2026Ej5.Data;

public class Persistencia
{
    private static readonly List<Sucursal> Sucursales = new List<Sucursal>();
    private static readonly List<Vehiculo> Vehiculos = new List<Vehiculo>();
    private static readonly List<Responsable> Responsables = new List<Responsable>();

    private static void InicializarResponsables()
    {
        Responsables.Add(new Responsable("Carlos Gómez", "25444111", "3815551111"));
        Responsables.Add(new Responsable("Laura Pérez", "30111222", "3815552222"));
    }

    private static void InicializarSucursales()
    {
        Sucursales.Add(new Sucursal("SUC01", "Av. Belgrano 1200", "Tucumán", Responsables[0]));
        Sucursales.Add(new Sucursal("SUC02", "San Martín 450", "Yerba Buena", Responsables[1]));
    }

    private static void InicializarVehiculos()
    {
        Vehiculos.Add(new VehiculoElectrico("AE123FG", "Renault", "Kangoo E-Tech", 2020, 1000, Sucursales[0], 16));
        Vehiculos.Add(new VehiculoElectrico("AF456HI", "Ford", "E-Transit", 2021, 1300, Sucursales[1], 16));
        Vehiculos.Add(new VehiculoCombustible("AC789JK", "Iveco", "Daily", 2023, 1200, Sucursales[0], 8, 1.5));
        Vehiculos.Add(new VehiculoCombustible("AD321LM", "Mercedes", "Sprinter", 2020, 1200, Sucursales[1], 7, 1));
  
    }
    public static List<Vehiculo> GetVehiculos()
    {
        return Vehiculos;
    }

    public static Vehiculo? GetVehiculo(string patente)
    {
        return Vehiculos.Find(v => v.GetPatente() == patente);
    }

    public static void InicializarDatos()
    {
        InicializarResponsables();
        InicializarSucursales();
        InicializarVehiculos();
    }
}
