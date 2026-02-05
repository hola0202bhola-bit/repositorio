using System.Collections.Generic;

namespace MyConsoleApp.Core
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string ISBN { get; set; }
        public string Genero { get; set; }
        public int AnioPublicacion { get; set; }
        public string Editorial { get; set; }
        public List<Autor> Autores { get; set; }
    }
}