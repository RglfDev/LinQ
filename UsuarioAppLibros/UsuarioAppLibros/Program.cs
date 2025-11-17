using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsuarioAppLibros
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("-----------LISTA COMPLETA DE LIBROS-----------");

            var allBooks = SampleData.Books //Es un array de libros de SampleData
                .Select((book, index) => new
                {
                    Index = index,
                    Book = book.Title
                }).ToList();

            foreach (var b in allBooks)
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
                .Select((book, index) => new
                {
                    Indice = index,
                    Titulo = book.Title,
                }).Skip(startIndex - 1).Take(endIndex - startIndex + 1).ToList();
            //Con skip y take, se recogen los valores comprendidos desde la posicion incial -1 y la posicion final
            //En .Take() se pone como parámetro el numero de objetos que tiene que sacar, para ello habra que calcular la longitud
            //Skip te posiciona en el sitio, y Take coge el numero de elementos que le indiquemos desde la posicion en la que nos ha situado el SKIP
            //El Skip siempre será -1 y el Take sera siempre +1 por tema de que los indices empiezan en 0.

            Console.WriteLine($"Libros filtrados desde {startIndex} hasta {endIndex}");

            foreach (var b in partialBooks)
            {
                Console.WriteLine($"{b.Indice + 1}.- {b.Titulo}");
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
