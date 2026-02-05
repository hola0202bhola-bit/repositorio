using System;
using System.Collections.Generic;
using System.Linq;
using MyConsoleApp.Core;

namespace MyConsoleApp.Application
{
    public class BookService
    {
        private List<Libro> _books;

        public BookService()
        {
            _books = new List<Libro>();
            InitializeDummyData();
        }

        private void InitializeDummyData()
        {
            var autor1 = new Autor { Nombre = "Octavio", Apellido = "Paz", PaisOrigen = "Mexico", FechaNacimiento = new DateTime(1914, 3, 31) };
            var autor2 = new Autor { Nombre = "Gabriel", Apellido = "Garcia Marquez", PaisOrigen = "Colombia", FechaNacimiento = new DateTime(1927, 3, 6) };
            var autor3 = new Autor { Nombre = "Julio", Apellido = "Verne", PaisOrigen = "Francia", FechaNacimiento = new DateTime(1828, 2, 8) };
            var autor4 = new Autor { Nombre = "Jane", Apellido = "Austen", PaisOrigen = "Reino Unido", FechaNacimiento = new DateTime(1775, 12, 16) };

            _books.Add(new Libro
            {
                Titulo = "Cien años de soledad",
                ISBN = "978-0307474472",
                Genero = "Realismo Mágico",
                AnioPublicacion = 1967,
                Editorial = "Editorial Sudamericana",
                Autores = new List<Autor> { autor2 }
            });

            _books.Add(new Libro
            {
                Titulo = "El laberinto de la soledad",
                ISBN = "978-9681603014",
                Genero = "Ensayo",
                AnioPublicacion = 1950,
                Editorial = "Fondo de Cultura Económica",
                Autores = new List<Autor> { autor1 }
            });

            _books.Add(new Libro
            {
                Titulo = "Veinte mil leguas de viaje submarino",
                ISBN = "978-0451529571",
                Genero = "Ciencia Ficción",
                AnioPublicacion = 1870,
                Editorial = "Hetzel",
                Autores = new List<Autor> { autor3 }
            });

            _books.Add(new Libro
            {
                Titulo = "Orgullo y prejuicio",
                ISBN = "978-0141439518",
                Genero = "Novela Romántica",
                AnioPublicacion = 1813,
                Editorial = "T. Egerton, Whitehall",
                Autores = new List<Autor> { autor4 }
            });

            _books.Add(new Libro
            {
                Titulo = "Un mundo feliz",
                ISBN = "978-0060850524",
                Genero = "Ciencia Ficción",
                AnioPublicacion = 1932,
                Editorial = "Chatto & Windus",
                Autores = new List<Autor> { new Autor { Nombre = "Aldous", Apellido = "Huxley", PaisOrigen = "Reino Unido", FechaNacimiento = new DateTime(1894, 7, 26) } }
            });
        }

        // Use Case methods will go here

        public List<Libro> GetSciFiBooks()
        {
            return _books.Where(b => b.Genero == "Ciencia Ficción").ToList();
        }

        public List<Libro> GetBooksByAuthor(string authorName)
        {
            return _books.Where(b => b.Autores != null && b.Autores.Any(a => (a.Nombre + " " + a.Apellido).Contains(authorName))).ToList();
        }

        public List<Libro> GetBooksByAuthorNationality(string nationality)
        {
            return _books.Where(b => b.Autores != null && b.Autores.Any(a => a.PaisOrigen == nationality)).ToList();
        }

        public List<Autor> GetAuthorsOfRomanticNovels()
        {
            return _books.Where(b => b.Genero == "Novela Romántica")
                         .SelectMany(b => b.Autores)
                         .Distinct()
                         .ToList();
        }

        public void AddBook(Libro newBook)
        {
            _books.Add(newBook);
        }
    }
}
