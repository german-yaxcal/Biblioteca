// EJEMPLO DE COMO CREAR UNA CLASE EN POO
using System;
using Microsoft.VisualBasic;
//Clase que representa un vehiculo
public class Vehiculo
{
    //Atributos de la clase Vehiculo
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Anio { get; set; }

    //Constructor de la clase Vehiculo
    public Vehiculo(string marca, string modelo, int anio)
    {
        this.Marca = marca;
        this.Modelo = modelo;
        this.Anio = anio;
    }
    // Metodo para acceder a los atributos
    public string marca
    {
        get => Marca;
        set => Marca = value;
    }
    public string modelo
    {
        get => Modelo;
        set => Modelo = value;
    }
    public int anio
    {
        get => Anio;
        set
        {
            if (value > 1990 && value < DateTime.Now.Year)
            {
                Anio = value;
            }
            else
            {
                throw new ArgumentException("El año debe ser mayor que 1990.");
            }
        }
    }
    //Metodo para mostrar informacion de la clase
    public void MostrarInformacion()
    {
        Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}");
    }

}
    //CODIGO PARA EVALUAR MI VEHICULO SEGUN EL AÑO
    public partial class Program
    {
        public static void Main(string[] args)
        {
            var miAuto = new Vehiculo("Toyota", "Corolla", 2020);
            miAuto.MostrarInformacion();
            miAuto.anio = 2022;
            miAuto.MostrarInformacion();
        }
    }