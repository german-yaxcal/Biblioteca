// EJEMPLO DE COMO CREAR UNA CLASE EN POO
using System;
using Microsoft.VisualBasic;

//Clase que representa un libro
public class Libro
{
    //Atributos de la clase Libro
    public string Nombre { get; set; }
    public string Autor { get; set; }
    public int AnioEdicion { get; set; }

    //Constructor de la clase Libro
    public Libro(string nombre, string autor, int anioEdicion)
    {
        this.Nombre = nombre;
        this.Autor = autor;
        this.AnioEdicion = anioEdicion;
    }

    // Métodos para acceder a los atributos
    public string nombre
    {
        get => Nombre;
        set => Nombre = value;
    }
    public string autor
    {
        get => Autor;
        set => Autor = value;
    }
    public int anioEdicion
    {
        get => AnioEdicion;
        set
        {
            if (value > 1400 && value <= DateTime.Now.Year)
            {
                AnioEdicion = value;
            }
            else
            {
                throw new ArgumentException("El año de edición debe ser mayor que 1400 y menor o igual al año actual.");
            }
        }
    }

    //Método para mostrar información de la clase
    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}, Autor: {Autor}, Año de edición: {AnioEdicion}");
    }
}

//CODIGO PARA EVALUAR MI LIBRO SEGUN EL AÑO DE EDICION
public partial class Program
{
    public static void Main(string[] args)
    {
        var libro1 = new Libro("Cien años de soledad", "Gabriel García Márquez", 1967);
        var libro2 = new Libro("Don Quijote de la Mancha", "Miguel de Cervantes", 1605);
        var libro3 = new Libro("El Principito", "Antoine de Saint-Exupéry", 1943);

        libro1.MostrarInformacion();
        libro2.MostrarInformacion();
        libro3.MostrarInformacion();

        // Ejemplo de modificar el año de edición de uno de los libros
        libro1.anioEdicion = 1985;
        libro1.MostrarInformacion();
    }
}