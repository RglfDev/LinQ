using System;
using System.Linq;

namespace AppLibros
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ///Mostrar todos los títulos de libros.
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Mostrar todos los títulos de libros");
            Console.WriteLine("-------------------------------------");

            var query1 = from b in Books.GetBooks()
                         select b.Title;

            foreach (var book in query1)
            {
                Console.WriteLine($"Titulo: {book}");
            }

            ///Filtrar libros con precio mayor a 500.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Filtrar libros con precio mayor a 500");
            Console.WriteLine("-------------------------------------");

            var query2 = (from b in Books.GetBooks()
                         .Where(b => b.Price > 500)
                          select new
                          {
                              Titulo = b.Title,
                              Autor = b.Author,
                              Precio = b.Price,
                          }).ToList();

            foreach (var book in query2)
            {
                Console.WriteLine($"{book.Titulo}\nAutor: {book.Autor} - Precio: {book.Precio}");
            }

            //Ordenar los libros por fecha de publicación (más recientes primero).
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Ordenar los libros por fecha de publicación (más recientes primero)");
            Console.WriteLine("-------------------------------------");

            var query3 = Books.GetBooks()
                .OrderByDescending(b => b.DateOfRelease)
                 .Select(b => new { b.Title, b.DateOfRelease }).ToList();

            foreach (var book in query3)
            {
                Console.WriteLine($"Libro: {book.Title}, Fecha: {book.DateOfRelease}");
            }

            //Contar cuántos libros hay de un autor concreto (por ejemplo, "Bob Robson").
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Contar cuántos libros hay de un autor concreto (por ejemplo, \"Bob Robson\").");
            Console.WriteLine("-------------------------------------");

            var query4 = Books.GetBooks()
                .Count(b => b.Author == "Bob Robson");

            Console.WriteLine($"Hay {query4} libros de Bob Robson");

            //Mostrar todos los títulos junto con su editorial
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Mostrar todos los títulos junto con su editorial");
            Console.WriteLine("-------------------------------------");

            var query5 = (from publisher in SampleData.Publishers
                          join book in SampleData.Books
                          on publisher equals book.Publisher
                          select new { Titulo = book.Title, ED = publisher.Name }).ToList();

            foreach (var book in query5)
            {
                Console.WriteLine($"Titulo: {book.Titulo} - ED: {book.ED}");
            }

            //Filtrar libros cuyo precio sea menor a 30.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Filtrar libros cuyo precio sea menor a 30.");
            Console.WriteLine("-------------------------------------");

            var query6 = Books.GetBooks()
                        .Where(b => b.Price < 500).ToList();

            foreach (var book in query6)
            {
                Console.WriteLine($"Libro: {book.Title} -> Precio: {book.Price}");
            }

            //Obtener todos los libros de un tema específico (por ejemplo, "Terror").
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Obtener todos los libros de un tema específico (por ejemplo, \"Terror\").");
            Console.WriteLine("-------------------------------------");

            var query7 = (from book in SampleData.Books
                          join subject in SampleData.Subjects
                          on book.Subject equals subject
                          where (subject.Name == "Terror")
                          select new { Titulo = book.Title, Genero = subject.Name }).ToList();

            foreach (var book in query7)
            {
                Console.WriteLine($"Libro: {book.Titulo} ---> Genero: {book.Genero}");
            }

            //Listar los autores (nombre y apellido) de todos los libros publicados por “Joe Publishing”.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Listar los autores (nombre y apellido) de todos los libros publicados por “Joe Publishing”.");
            Console.WriteLine("-------------------------------------");

            var query8 = (from book in SampleData.Books
                          from author in book.Authors
                          join publisher in SampleData.Publishers
                          on book.Publisher equals publisher
                          where publisher.Name == "Joe Publishing"
                          where book.Publisher.Name == "Joe Publishing"
                          select new { Titulo = book.Title, Nombre = author.FirstName, Apellido = author.LastName }).ToList();


            foreach (var book in query8)
            {
                Console.WriteLine($"Libro: {book.Titulo} *--> Nombre completo: {book.Nombre} {book.Apellido}");
            }

            //Obtener el precio promedio de los libros..
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Obtener el precio promedio de los libros.");
            Console.WriteLine("-------------------------------------");

            var query9 = Books.GetBooks()
                         .Average(b => b.Price);

            Console.WriteLine($"La media de precios es de {query9:0.00}");

            //Mostrar cada editorial junto con el número de libros que ha publicado.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Mostrar cada editorial junto con el número de libros que ha publicado.");
            Console.WriteLine("-------------------------------------");

            var query10 = (from book in SampleData.Books
                           join publisher in SampleData.Publishers
                           on book.Publisher equals publisher
                           group book by publisher.Name into g
                           orderby g.Key
                           select new
                           {
                               Editorial = g.Key,
                               Libros = g.Count(),
                           }).ToList();

            foreach (var book in query10)
            {
                Console.WriteLine($"{book.Editorial}: {book.Libros} Libros");

            }


            //Mostrar los autores y el número total de libros que han escrito.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Mostrar los autores y el número total de libros que han escrito.");
            Console.WriteLine("-------------------------------------");

            var query11 = (from book in Books.GetBooks()
                           group book by book.Author into g
                           select new
                           {
                               Autor = g.Key,
                               Cantidad = g.Count()
                           }).ToList();


            foreach (var book in query11)
            {
                Console.WriteLine($"{book.Autor}: {book.Cantidad} Libros");

            }


            //Mostrar el libro más caro y el más barato.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Mostrar el libro más caro y el más barato.");
            Console.WriteLine("-------------------------------------");


            var query12Max = Books.GetBooks()
                .Max(b => b.Price);

            var query12Min = Books.GetBooks()
                .Min(b => b.Price);

            Console.WriteLine($"El precio maximo de los libros es de {query12Max} y el minimo es {query12Min}");


            //Mostrar los títulos de los libros ordenados por número de páginas descendente.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Mostrar los títulos de los libros ordenados por número de páginas descendente.");
            Console.WriteLine("-------------------------------------");

            var query13 = SampleData.Books
                .OrderByDescending(b => b.PageCount)
                .Select(b => new
                {
                    Titulo = b.Title,
                    Paginas = b.PageCount,
                }).ToList();

            foreach (var book in query13)
            {
                Console.WriteLine($"Libro: {book.Titulo} -- Páginas: {book.Paginas}");
            }

            //Buscar si existe algún libro publicado antes del año 2000.
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Buscar si existe algún libro publicado antes del año 2000.");
            Console.WriteLine("-------------------------------------");


            var query14 = SampleData.Books.Any(b => b.PublicationDate.Year < 2000);

            Console.WriteLine(query14);


            //----------------------------------------------- ORDER BY -------------------------------------------
            //Ordenar los libros por título (alfabéticamente).
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Ordenar los libros por título (alfabéticamente)");
            Console.WriteLine("-------------------------------------");

            var ob1 = Books.GetBooks()
                .Select((book, index) => new { Indice = index, Titulo = book.Title })
                .OrderBy(b => b.Indice).ToList();

            foreach(var book in ob1)
            {
                Console.WriteLine($"{book.Indice} - {book.Titulo}");
            }


            //Ordenar los libros por precio (de menor a mayor)
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Ordenar los libros por precio (de menor a mayor)");
            Console.WriteLine("-------------------------------------");

            var ob2 = Books.GetBooks()
                .Select(book => new { Titulo = book.Title, Precio = book.Price })
                .OrderBy(b => b.Precio).ToList();

            foreach (var book in ob2)
            {
                Console.WriteLine($"{book.Titulo} - {book.Precio}");
            }

            //Ordenar los libros por fecha de publicación (más recientes primero)
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Ordenar los libros por fecha de publicación (más recientes primero)");
            Console.WriteLine("-------------------------------------");

            var ob3 = Books.GetBooks()
                .Select(book => new { Titulo = book.Title, Fecha = book.DateOfRelease })
                .OrderByDescending(b=> b.Fecha).ToList();

            foreach (var book in ob3)
            {
                Console.WriteLine($"{book.Titulo} - {book.Fecha}");
            }

            //Ordenar los libros por autor y luego por título
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Ordenar los libros por autor y luego por título");
            Console.WriteLine("-------------------------------------");

            var ob4 = Books.GetBooks()
                .Select(book => new { Autor = book.Author, Titulo = book.Title })
                .OrderBy(b => b.Autor)
                .ThenBy(b => b.Titulo).ToList();

            foreach (var book in ob4)
            {
                Console.WriteLine($"{book.Autor} - {book.Titulo}");
            }


            //Ordenar los libros por autor y luego por título
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Ordenar los libros por autor y luego por título");
            Console.WriteLine("-------------------------------------");

            var ob5 = SampleData.Books
                .Select(book => new { Titulo = book.Title, Paginas = book.PageCount })
                .OrderByDescending(b => b.Paginas).ToList();

            foreach (var book in ob5)
            {
                Console.WriteLine($"{book.Titulo} - {book.Paginas}");
            }

            //Ordenar los libros por precio y luego por título
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Ordenar los libros por precio y luego por título");
            Console.WriteLine("-------------------------------------");

            var ob6 = Books.GetBooks()
                .Select(book => new { Titulo = book.Title, Precio = book.Price })
                .OrderByDescending(b => b.Precio)
                .ThenBy(b=>b.Titulo).ToList();

            foreach (var book in ob6)
            {
                Console.WriteLine($"{book.Titulo} - {book.Precio}");
            }


            //----------------------------------------------- Group BY -------------------------------------------
            //Contar cuántos libros hay por autor
            Console.WriteLine();
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Contar cuántos libros hay por autor");
            Console.WriteLine("-------------------------------------");

            var gb1 = Books.GetBooks()
                .GroupBy(b => b.Author)
                .Select(g => new
                {
                    Autor = g.Key,
                    Libros = g.Count()
                }).ToList();

            foreach( var  book in gb1)
            {
                Console.WriteLine($"El autor {book.Autor} ha escrito {book.Libros} libros");
            }







        }
    }
    
}
