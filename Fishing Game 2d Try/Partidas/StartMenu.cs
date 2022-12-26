using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Memoria;
using Fishing_Game_2d_Try.Canyas;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Drawing;

namespace Fishing_Game_2d_Try.Partidas
{
    internal class StartMenu
    {
        private List<Pescador> pescadores = new List<Pescador>();

        public void MostrarPersonajes(int contador)
        {
            string path = @"..\..\..\Memoria\pescadores.json";
            string json = File.ReadAllText(path);
            pescadores = JsonSerializer.Deserialize<List<Pescador>>(json);
            int indicePersonaje = pescadores.Count;
            ConsoleKeyInfo boton;
            if (pescadores.Count == 0) //Condicional para crear nuevo personaje en caso de que no haya uno
            {
                do
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Crear nuevo personaje");
                    Console.ForegroundColor = ConsoleColor.White;
                    boton = Console.ReadKey(true);
                } while (boton.Key != ConsoleKey.Enter);
                CrearPersonaje(indicePersonaje);
                MostrarPersonajes(contador);
            }
            else
            {
                Console.Clear();
                for (byte i = 0; i <= pescadores.Count; i++)
                {
                    if (i == contador && contador != pescadores.Count)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(pescadores[i].Nickname);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    if (i != contador && i != pescadores.Count)
                        Console.WriteLine(pescadores[i].Nickname);
                    if (i == contador && contador == pescadores.Count)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Crear nuevo personaje");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    if (i != contador && i == pescadores.Count)
                        Console.WriteLine("Crear nuevo personaje");
                }
                EleccionPersonaje(contador);
            }
        }
        private void EleccionPersonaje(int contador)
        {
            ConsoleKeyInfo boton;
            do
            {
                boton = Console.ReadKey(true);
            } while (boton.Key != ConsoleKey.Enter && boton.Key != ConsoleKey.Escape && boton.Key != ConsoleKey.UpArrow && boton.Key != ConsoleKey.DownArrow);
            if (contador != pescadores.Count && boton.Key == ConsoleKey.DownArrow)
            {
                contador++;
                MostrarPersonajes(contador);
            }
            if (contador != 0 && boton.Key == ConsoleKey.UpArrow)
            {
                contador--;
                MostrarPersonajes(contador);
            }
            if (boton.Key == ConsoleKey.Enter && contador != pescadores.Count)  //Empieza la partida y la guarda cuando termine
            {
                string pathPescadores = @"..\..\..\Memoria\pescadores.json";
                var options = new JsonSerializerOptions { WriteIndented = true };
                Partida partida = new Partida();
                partida.MostrarMenu(pescadores[contador]);
                string jsonPescadores = JsonSerializer.Serialize(pescadores, options);
                File.WriteAllText(pathPescadores, jsonPescadores);
                MostrarPersonajes(contador);
            }
            if(boton.Key == ConsoleKey.Enter && contador == pescadores.Count) 
                CrearPersonaje(contador);
            if (boton.Key == ConsoleKey.Escape && contador != pescadores.Count)
            {
                byte contadorAux = 0; // Contador para el menú de borrar personaje (Sí o No)
                BorrarPersonaje(contador, contadorAux);
            }
            MostrarPersonajes(contador);
        }
        private void CrearPersonaje(int indicePersonaje) // Para diferenciarlo del contador de oficios
        {   
            ConsoleKeyInfo boton;
            bool control = true;
            string nombre = "";
            string[] oficio = { "Cazador de Tesoros", "Pescador Tradicional" };
            byte contador = 0; //Para la selección de oficio
            string pathCanyas = @"..\..\..\Canyas\canyas.json";
            string pathPescadores = @"..\..\..\Memoria\pescadores.json";
            var options = new JsonSerializerOptions { WriteIndented= true };

            while (control) //Asignación de nombre al personaje
            {   
                Console.Clear();
                Console.Write("Introduce el nombre del personaje: ");
                nombre = Console.ReadLine();
                if (nombre.Length <= 15 && nombre.Length > 0)
                    control = false;
                else 
                {
                    if (nombre.Length > 15)
                    {   
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.WriteLine("El nombre no puede contener más de 15 carácteres");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    if (nombre.Length == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Por favor, introduce un nombre");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    do
                    {
                        boton = Console.ReadKey(true); //para darle a enter y continuar con introduccion de nombre
                    } while (boton.Key != ConsoleKey.Enter);
                }
            }
            control = true;
            pescadores.Add(new Pescador());
            pescadores[indicePersonaje].Nickname = nombre;
            do //Elección de oficio del personaje
            {
                Console.Clear();
                for(int i = 0; i < oficio.Length; i++)
                {
                    if (i == contador)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(oficio[i]);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else Console.WriteLine(oficio[i]);
                }
                boton = Console.ReadKey(true);
                if (contador != oficio.Length - 1 && boton.Key == ConsoleKey.DownArrow)
                    contador++;
                if(contador != 0 && boton.Key == ConsoleKey.UpArrow)
                    contador--;
            }while(boton.Key != ConsoleKey.Enter);
            pescadores[indicePersonaje].Oficio = oficio[contador];

            string jsonCanyas = File.ReadAllText(pathCanyas);
            List<CanyaPescar> canyas = JsonSerializer.Deserialize<List<CanyaPescar>>(jsonCanyas);

            switch (pescadores[indicePersonaje].Oficio)
            {
                case "Cazador de Tesoros":
                    pescadores[indicePersonaje].Inventario.CanyasPescar.Add(new CanyaPescar());
                    pescadores[indicePersonaje].Inventario.CanyasPescar[0] = canyas.Find(x => x.Nombre == "Caña sin Cebo");
                    break;
                case "Pescador Tradicional":
                    pescadores[indicePersonaje].Inventario.CanyasPescar.Add(new CanyaPescar());
                    pescadores[indicePersonaje].Inventario.CanyasPescar[0] = canyas.Find(x => x.Nombre == "Caña de Madera");
                    break;
            }
            string jsonPescadores = JsonSerializer.Serialize(pescadores, options);
            File.WriteAllText(pathPescadores, jsonPescadores);
            MostrarPersonajes(indicePersonaje);
        }
        private void BorrarPersonaje(int indicePersonaje, int contador)
        {
            string[] borrarPersonaje = { "Sí", "No" };
            ConsoleKeyInfo boton;
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Seguro que quieres borrar a " + pescadores[indicePersonaje].Nickname + "?");
                Console.ForegroundColor = ConsoleColor.White;
                for (byte i = 0; i < borrarPersonaje.Length; i++)
                {
                    if (i == contador)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(borrarPersonaje[i]);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else Console.WriteLine(borrarPersonaje[i]);
                }
                boton = Console.ReadKey(true);
            } while (boton.Key != ConsoleKey.Enter && boton.Key != ConsoleKey.UpArrow && boton.Key != ConsoleKey.DownArrow);
            
            if(boton.Key == ConsoleKey.DownArrow && contador != 1)
            {
                contador++;
                BorrarPersonaje(indicePersonaje, contador);
            }
            if(boton.Key == ConsoleKey.UpArrow && contador != 0)
            {
                contador--;
                BorrarPersonaje(indicePersonaje, contador);
            }
            if(boton.Key == ConsoleKey.Enter && contador == 0)
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string pathPescadores = @"..\..\..\Memoria\pescadores.json";
                pescadores.RemoveAt(indicePersonaje);
                string jsonPescadores = JsonSerializer.Serialize(pescadores, options);
                File.WriteAllText(pathPescadores, jsonPescadores);
                if(indicePersonaje != 0)
                    indicePersonaje--;
                MostrarPersonajes(indicePersonaje);
            }
            if(boton.Key == ConsoleKey.Enter && contador == 1)
            {
                MostrarPersonajes(indicePersonaje);
            }
        }
    }
}
