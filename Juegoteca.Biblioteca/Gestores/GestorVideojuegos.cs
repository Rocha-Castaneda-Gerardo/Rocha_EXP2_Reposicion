using System;
using System.Collections.Generic;
using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Gestores
{
    public class GestorVideojuegos : IGestorVideojuegos
    {
        public List<Videojuego> JuegosDisponibles { get; set; }

        public GestorVideojuegos()
        {
            JuegosDisponibles = new List<Videojuego>();
        }

        public void AgregarJuego(Videojuego juego)
        {
            if (juego != null && !JuegosDisponibles.Exists(j => j.Titulo.Equals(juego.Titulo, StringComparison.OrdinalIgnoreCase)))
                JuegosDisponibles.Add(juego);
        }

        public bool EliminarJuego(Videojuego juego) => JuegosDisponibles.Remove(juego);

        public bool EliminarPorIndice(int indice)
        {
            if (indice >= 0 && indice < JuegosDisponibles.Count)
            {
                JuegosDisponibles.RemoveAt(indice);
                return true;
            }
            return false;
        }

        public List<Videojuego> BuscarPorTitulo(string texto)
        {
            var resultados = new List<Videojuego>();
            if (string.IsNullOrWhiteSpace(texto)) return resultados;

            foreach (var juego in JuegosDisponibles)
            {
                if (juego.Titulo.Contains(texto, StringComparison.OrdinalIgnoreCase))
                    resultados.Add(juego);
            }
            return resultados;
        }

        public void LimpiarCatalogo() => JuegosDisponibles.Clear();

        public void QuickSort(List<Videojuego> lista) => throw new NotImplementedException();
        public List<Videojuego> MergeSort(List<Videojuego> lista) => throw new NotImplementedException();
        public int BusquedaBinaria(string titulo) => throw new NotImplementedException();
    }
}
