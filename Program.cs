// EJEMPLO DE COMO CREAR UNA CLASE EN POO
using System;
using Microsoft.VisualBasic;
//Clase que representa una biblioteca
public class BIBLIOTECA
{
    //Atributos de la clase Vehiculo
    public string Nombre_Libro { get; set; }
    public string Autor { get; set; }
    public int Edicion { get; set; }

    //Constructor de la clase Vehiculo
    public BIBLIOTECA(string Nombre_Libro, string Autor, int Edicion)
    {
        this.Nombre_Libro = Nombre_Libro;
        this.Autor = Autor;
        this.Edicion = Edicion;
    }
    // Metodo para acceder a los atributos
    public string Nombre_Libro
    {
        get => Nombre_Libro;
        set => Nombre_Libro = value;
    }
    public string Autor
    {
        get => Autor;
        set => Autor = value;
    }
    public int Edicion
    {
        get => Edicion;
        set
        {
            if (value > 1990 && value < DateTime.Now.Year)
            {
                Edicion = value;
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
        Console.WriteLine($"Nombre del libro: {Nombre_Libro}, Autor: {Autor}, Edición: {Edicion}");
    }

}
    //CODIGO PARA EVALUAR MI libro SEGUN EL AÑO
    public class Program
    {
        public static void Main(string[] args)
        {
            var miLibro = new Name_libro("Dragon Ball", "Akira Toriyama", 1985);
            miLibro.MostrarInformacion();
            miLibro.Edicion = 1985;
            miLibro.MostrarInformacion();
        }
    }