using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static Linq.Program;

namespace Linq
{
    internal class Program
    {

        public class Book2
        {
            public string Title { get; set; }
        }

        static void Main(string[] args)
        {
            //string[] words = { "Hello", "linq", "Beautifl", "word" };

            //foreach (string word in words)
            //{
            //    if (word.Length > 5)
            //    {
            //        Console.WriteLine(word);
            //    }
            //}

            //Esta consulta de linq hace exactamente la misma funcionalidad que el foreach de arriba. devuelve una coleccion
            //var shortWords = from word in words
            //                 where word.Length <= 5
            //                 select word;

            //foreach(var word in shortWords) Console.WriteLine(word);



            //----------------------------------------------------------------------------------------------------------------//
            //--------------------------------------------- LINQ -------------------------------------------------------------//

            //Book2[] books = {
            //    new Book2{ Title = "LINQ IN ACTION"},
            //    new Book2{ Title = "LINQ FOR FUN"},
            //    new Book2{ Title = "LINQ EXTREME"},
            //};

            ////DEVUELVE LOS TITULOS QUE CONTIENEN LA PALABRA ACTION

            //var titles = books
            //    .Where(Book => Book.Title.Contains("ACTION"))
            //    .Select(Book => Book.Title).ToList();

            //foreach (var title in titles)
            //{
            //    Console.WriteLine(title);

            //}



            //Console.WriteLine("----------- Sacar los libros en mayusculas cuyo titulo sea mayor de 10 letras ----------- ");

            //string[] books = { "Historias divertidas", "Todo lo que necesitas", "Reglas de C#", "Good Morning New York" };

            //var query = (from book in books
            //            where book.Length > 10
            //            orderby book
            //            select new { Book = book.ToUpper() }).ToList();

            //foreach (var q in query)
            //{
            //    Console.WriteLine(q);
            //}

            //Misma query de antes sacando solo los registros (antes sacabamos con la propiedad BOOK)
            //var newTitles = (from book in newBooks
            //                where book.Length > 10
            //                orderby book
            //                select book.ToUpper()).ToList();

            //foreach (var title in newTitles)
            //{
            //    Console.WriteLine(title);

            //}



            //Console.WriteLine("----------- Sacar lel titulo y precio de los libros cuyo titulo sea menor de 10 letras -----------")

            //List<Books> books = Books.GetBooks();
            //var bookTitles = from b in books
            //                 where b.Title.Length >10
            //                 orderby b.Price
            //                 select new {b.Title, b.Price};

            //List < Books > books = Books.GetBooks();
            //var bookTitles = (from b in books
            //                 where b.Title.Length > 10
            //                 orderby b.Price
            //                 select new { LIBRO = b.Title, PRECIO = b.Price }).ToList();

            //Misma query que la de antes pero con lambda
            //var listaPRecios = Books.GetBooks()
            //    .Where(b => b.Title.Length > 10)
            //    .OrderBy(b => b.Price)
            //    .Select(b => b.Title).ToList();


            // ----------------------     INTERFAZ IENUMERABLE es una interfaz propia de linq que hace lo mismo que un LIST.-----------------------
            //LA diferencia entre ambas es que IENumerable da por defecto indice a sus componentes

            //IEnumerable<Books> books =
            //    (Books.GetBooks().Where(b => b.Price <= 1500)).ToList();

            //List<Books>books2=
            //    (Books.GetBooks().Where(b=>b.Price > 250)).ToList();




            //------------------------Expresion de consulta (SQL)----------------------------------

            ////operador lambda
            //IEnumerable <Books> books = 
            //    Books.GetBooks()
            //    .Where(b=> b.Price <= 1500 || b.Title == "Programming in C#")
            //    .ToList();

            ////clasica
            //var books2 = (from bo in Books.GetBooks()
            //              where bo.Price <= 1500 && bo.Title == "Programming in C#"
            //              select bo).ToList();



            ////Guardando datos en IEnumerables con tipos definidos
            //IEnumerable<string> titles = Books.GetBooks() //Aqui guardamos los titulso en Strings
            //    .Select(book => book.Title).ToList();
            //IEnumerable<decimal> prices = Books.GetBooks() //Aqui guardamos los precios en Decimal
            //    .Select(book => book.Price).ToList();

            //foreach (string title in titles)
            //{
            //    Console.WriteLine(title);
            //}

            //foreach(decimal price in prices)
            //{
            //    Console.WriteLine(price);
            //}


            ////--------------------- Guardando objetos en IEnumerable con linq ---------------------

            ////Creacion de objetos en IEnumerable(Lista) en formato convencional
            //var libros = (from book in Books.GetBooks()
            //             select new
            //             {
            //                 Titulo = book.Title,
            //                 Precio = book.Price,
            //             }).ToList();
            ////Creacion de objetos en IEnumerable(Lista) en formato lambda
            //var librosLambda = Books.GetBooks()
            //    .Select(b => new
            //    {
            //        Titulo = b.Title,
            //        Precio = b.Price,
            //    }).ToList();

            ////Impresion de los atributos de los objetos LIBRO creados.
            //foreach (var libro in libros)
            //{
            //    Console.WriteLine($"{libro.Titulo} - {libro.Precio}");
            //}

            ////Generar o etiquetar elementos con un indice (se crean dos variables de paso(book e indice))

            //var books = Books.GetBooks()
            //    .Select((book,index)=> new
            //    {
            //        index,
            //        book.Title
            //    }).OrderBy(book=>book.Title).ToList();

            //foreach (var libro in books)
            //{
            //    Console.WriteLine($"{libro.index} - {libro.Title}");
            //}



            ////--------------------------  DISTINC (Saca valores sin duplicarlos)  ---------------------------------

            //var authors = (from book in Books.GetBooks()
            //               select new { Autor = book.Author }).ToList(); //Sin distinct

            //var authors2 = (from book in Books.GetBooks()
            //              select new { Autor = book.Author }).Distinct().ToList();  //Con distinct



            ////--------------------------  Operadores de Acumulacion: Sum, Count, Min, Max, AVG  ---------------------------------

            //var minPrice = Books.GetBooks().Min(book => book.Price); //Menor precio, devuelve decimal ya que el atributo es decimal
            //var maxPrice = Books.GetBooks().Max(book => book.Price); //Mayor precio, devuelve decimal ya que el atributo es decimal
            //var totalPrice = Books.GetBooks().Sum(book => book.Price); //Suma de todos los precios de los libros, devuelve decimal ya que el atributo es decimal
            //var mediaPrice = Books.GetBooks().Average(book => book.Price); //Media de los precios, devuelve decimal ya que el atributo es decimal
            //var librosBaratos = Books.GetBooks().Where(book=>book.Price<50).Count(); //Cuenta los libros que valgan menos de 50. Aqui se devuelve un entero con la cuenta



            ////Creando objetos y ordenandolos en una lista.

            //var librosOrdenados = (from book in Books.GetBooks()
            //                       orderby book.Author, book.Price descending, book.Title
            //                       select new
            //                       {
            //                           Autor = book.Author,
            //                           Precio = book.Price,
            //                           Titulo = book.Title,
            //                       }).ToList();

            //Console.WriteLine($"Libros ordenados:");

            //foreach (var libro in librosOrdenados)
            //{
            //    Console.WriteLine($"{libro.Titulo}");
            //    Console.WriteLine($"{libro.Autor}");
            //    Console.WriteLine($"{libro.Precio}");
            //}


            ////------------------------------------- ENCUENTROS (JOINS) --------------------------------------
            ////Se declaran dos variables en el join (publisher y book) los cuales hacen referencia a su coleccion en la Clase SampleData
            ////Y se igualan los atributos que comparten ambas colecciones (como en el join).(mirar la clase SampleData).
            ////Se recomienda usar el modo tradicional en vez del lambda, ya que se asemeja a SQL.

            //var query = (from publisher in SampleData.Publishers
            //            join book in SampleData.Books
            //            on publisher equals book.Publisher
            //            select new
            //            {
            //                Publicador = publisher.Name,
            //                TiuloLibro = book.Title,
            //            }).ToList();

            //foreach (var item in query)
            //{
            //    Console.WriteLine($"{item.Publicador} - {item.TiuloLibro}");

            //}

            ////Misma query de antes pero en formato Lambda
            //var queryLambda = SampleData.Publishers
            //    .Join(SampleData.Books, publisher => publisher, book => book.Publisher,
            //    (publisher, book)=> new
            //    {
            //        Publicador = publisher.Name,
            //        TiuloLibro = book.Title,
            //    }).ToList();



            ////--------------------------------------------JOIN DOBLE--------------------------------------------

            //var quryDoble = (from publisher in SampleData.Publishers
            //                 join book in SampleData.Books
            //                 on publisher equals book.Publisher
            //                 join subject in SampleData.Subjects
            //                 on book.Subject equals subject
            //                 select new
            //                 {
            //                     Editor = publisher.Name,
            //                     Book = book.Title,
            //                     Subject = subject.Name
            //                 }).ToList();

            //foreach (var book in quryDoble)
            //    Console.WriteLine($"{book.Editor} {book.Book} - {book.Subject}");


            ////---------------------------------------- LEFT JOIN -------------------------------------------

            //var leftQuery = (from publisher in SampleData.Publishers
            //                 join book in SampleData.Books
            //                 on publisher equals book.Publisher into publisherBooks //Es necesario volcar el join en una coleccion...
            //                 from book in publisherBooks.DefaultIfEmpty() //...Para decirle con una vriable que recorra todos los datos AUNQUE NO HAYA (DefaultIFEmpty())
            //                 select new
            //                 {

            //                     Editor = publisher.Name,
            //                     Libro = book == null ? "(no hay libro)" : book.Title,
            //                 }).ToList();

            //foreach (var libro in leftQuery)
            //    Console.WriteLine($"{libro.Editor} {libro.Libro}");



            //----------------------------------------- SKIP Y TAKE -------------------------------------------

            //Skip(): Salta un numero determinado de elementos
            //Take(): Muestra una secuenncia determinada de elementos
            //Este ejemplo de proyecto va ligado al metodo LeerEntero() situado al final del fichero

            Console.WriteLine("-----------LISTA COMPLETA DE LIBROS-----------");

            var allBooks = SampleData.Books //Es un array de libros de SampleData
                .Select ((book, index) => new
                {
                    Index = index,
                    Book = book.Title
                }).ToList();

            foreach(var b in allBooks)
            {
                Console.WriteLine($"{b.Index + 1,2} : {b.Book}");
            }

            Console.WriteLine("-------------------------------");
            int count = SampleData.Books.Count();
            Console.Write($"Elige un numero de inicio (1-{count})"); //Se le pide al usuario el valor minimo
            int startIndex = LeerEntero(1, count);  //Se llama a la funcion para validar si se ha metido un valor numerico

            Console.Write($"Elige un numero de fin (Entre {startIndex} y {count})");  //Se le pide al usuario el valor maximo
            int endIndex = LeerEntero(startIndex, count);  //Se llama a la funcion para validar si se ha metido un valor numerico

            Console.WriteLine("-------------------------------");

            //Mostrar el subconjunto
            var partialBooks = SampleData.Books
                .Select ((book, index) => new
                {
                    Indice = index,
                    Titulo = book.Title,
                }).Skip(startIndex - 1).Take(endIndex - startIndex + 1).ToList(); 
            //Con skip y take, se recogen los valores comprendidos desde la posicion incial -1 y la posicion final
            //En .Take() se pone como parámetro el numero de objetos que tiene que sacar, para ello habra que calcular la longitud
            //Skip te posiciona en el sitio, y Take coge el numero de elementos que le indiquemos desde la posicion en la que nos ha situado el SKIP
            //El Skip siempre será -1 y el Take sera siempre +1 por tema de que los indices empiezan en 0.

            Console.WriteLine($"Libros filtrados desde {startIndex} hasta {endIndex}");

            foreach(var b in partialBooks)
            {
                Console.WriteLine($"{b.Indice +1}.- {b.Titulo}");
            }

            Console.ReadKey();
        }

        static int LeerEntero(int min, int max)
        {
            int valor;
            bool valido;
            do
            {
                Console.Write(">");
                valido = int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max;

                if (!valido)
                {
                    Console.WriteLine($"El valor introducido no es válido. Por favor, ingresa un número entre {min} y {max}");
                }
            } while (!valido);
            return valor;
        }
    }
}
