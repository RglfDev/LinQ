using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PracticaEcoFitness
{
    internal class Program
    {
        static string Conexion()
        {
            string cadena = ConfigurationManager.ConnectionStrings["EcoFitnessConnectionString"].ConnectionString;
            return cadena;
        }


        static void Main(string[] args)
        {
            

            printLogo();

            
            Ejercicio1();   
            Ejercicio2();   
            Ejercicio3();   
            Ejercicio4();  
            Ejercicio5();   
            Ejercicio6();     
            Ejercicio7();  
            Ejercicio8();   
            Ejercicio9();  
            Ejercicio10();
                         
            Console.WriteLine("Saliendo de la base de datos...");

            Console.ReadKey();

        }

        static void Ejercicio1()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {

                //1.Listado de miembros por ciudad
                Console.WriteLine("1.Listado de miembros por ciudad");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej1 = (from m in db.Members
                           select new
                           {
                               Miembro = m.FullName,
                               Ciudad = m.City,
                           }).OrderBy(x => x.Ciudad)
                           .ToList();

                foreach (var m in ej1)
                {
                    Console.WriteLine($"\tCiudad: {m.Ciudad} -> {m.Miembro}");
                }
            }
        }

        static void Ejercicio2()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //2.Clases de un miembro específico
                Console.WriteLine();
                Console.WriteLine("2.Clases de un miembro específico");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                int respuesta;
                bool valido;

                do
                {
                    Console.Write("Introduce el ID del miembro que deseas consultar: ");
                    valido = int.TryParse(Console.ReadLine(), out respuesta) && respuesta > 0 && respuesta < db.Members.Count() + 1;

                    if (!valido)
                    {
                        Console.WriteLine($"Por Favor, introduce un número válido comprendido entre 1 y {db.Members.Count()}");
                    }
                } while (!valido);

                var ej2 = (from m in db.Members
                           join e in db.Enrollments
                           on m.MemberID equals e.MemberID
                           join c in db.Classes
                           on e.ClassID equals c.ClassID
                           where m.MemberID == respuesta
                           select new
                           {
                               NombreMiembro = m.FullName,
                               NumeroClase = c.ClassID,
                               Nombre = c.ClassName,
                               Categoria = c.Categories.CategoryName,
                           }).ToList();

                Console.WriteLine($"\tClases de {ej2.First().NombreMiembro}:  ");


                foreach (var clase in ej2)
                {
                    Console.WriteLine($"\tNº {clase.NumeroClase}: {clase.Nombre} - Categoria: {clase.Categoria}");
                }

            }
        }

        static void Ejercicio3()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //3.Clases más populares

                Console.WriteLine();
                Console.WriteLine("3. Top 5 clases con más apuntados:");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej3 = (from e in db.Enrollments
                           join m in db.Members
                           on e.MemberID equals m.MemberID
                           join c in db.Classes
                           on e.ClassID equals c.ClassID
                           group new { m, e } by c.ClassName into g
                           select new
                           {
                               Clase = g.Key,
                               Miembros = g.Count()
                           }).OrderByDescending(x => x.Miembros).Take(5).ToList();


                foreach (var clase in ej3)
                {
                    Console.WriteLine($"\tClase: {clase.Clase} - Apuntados: {clase.Miembros}");
                }

            }
        }

        static void Ejercicio4()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //4.Ingresos por categoría de clase

                Console.WriteLine();
                Console.WriteLine("4.Ingresos por categoría de clase");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();


                var ej4 = (from p in db.Payments
                           join c in db.Classes
                           on p.ClassID equals c.ClassID
                           join cat in db.Categories
                           on c.CategoryID equals cat.CategoryID
                           group p by cat.CategoryName into g
                           select new
                           {
                               Categoria = g.Key,
                               Ingresos = g.Sum(e => e.Amount)
                           }).OrderByDescending(x => x.Ingresos).ToList();


                foreach (var clase in ej4)
                {
                    Console.WriteLine($"\tCategoria: {clase.Categoria} ({clase.Ingresos})");
                }


            }
        }

        static void Ejercicio5()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //5.Entrenadores y numero de clases que dan
                Console.WriteLine();
                Console.WriteLine("5.Entrenadores y numero de clases que dan");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej5 = (from t in db.Trainers
                           join c in db.Classes
                           on t.TrainerID equals c.TrainerID
                           group c by (t.FirstName + " " + t.LastName) into g
                           select new
                           {
                               Entrenador = g.Key,
                               NumClases = g.Count(),

                           }).OrderByDescending(x => x.NumClases).ToList();

                foreach (var clase in ej5)
                {
                    Console.WriteLine($"\tNombre Completo: {clase.Entrenador} -> Nº de clases {clase.NumClases}");
                }

            }
        }

        static void Ejercicio6()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //6.Pagos mayores a 15 en 2025 
                Console.WriteLine();
                Console.WriteLine("6.Pagos mayores a 15 en 2025");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej6 = db.Payments
                          .Where(p => p.Amount > 15 && p.PaymentDate.Year == 2025)
                          .ToList()
                          .Select(p => new
                          {
                              IDPago=p.PaymentID,
                              Nombre = p.Members.FullName,
                              Clase = p.Classes.ClassName,
                              Cantidad=p.Amount,
                              FechaPago = Convert.ToDateTime($"{p.PaymentDate}").ToShortDateString()
                          }).OrderBy(p => p.FechaPago)
                          .ToList();

                foreach(var ej in ej6)
                {
                    Console.WriteLine($"ID: {ej.IDPago}, NombreCliente: {ej.Nombre}, Clase: {ej.Clase}" +
                        $", Cantidad:{ej.Cantidad}, Fecha del pago:{ej.FechaPago}");
                }
            }
        }

        static void Ejercicio7()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //7 TOP 5 Miembros con mas inscripciones 

                Console.WriteLine();
                Console.WriteLine("7.TOP 5 miembros con mas inscripciones");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej7 = (from m in db.Members
                           join e in db.Enrollments
                           on m.MemberID equals e.MemberID
                           group e by m.FullName into g
                           select new
                           {
                               Miembros = g.Key,
                               Inscripciones = g.Count()
                           }).OrderByDescending(x => x.Inscripciones).Take(5).ToList();

                foreach (var m in ej7)
                {
                    Console.WriteLine($"\tMiembro: {m.Miembros} -> Nº Inscripciones:{m.Inscripciones}");

                }


            }
        }

        static void Ejercicio8()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //8.Clases sin inscripciones 

                Console.WriteLine();
                Console.WriteLine("8.Clases sin inscripciones");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej8 = (from c in db.Classes
                           join e in db.Enrollments
                           on c.ClassID equals e.ClassID into left
                           from e in left.DefaultIfEmpty()
                           group e by c.ClassName into g
                           select new
                           {
                               Nombre = g.Key,
                               Afiliados = g.Count(x => x != null) == 0 ? "Aún no se ha apuntado nadie" : "Tiene inscripciones",
                           }).Where(x => x.Afiliados == "Aún no se ha apuntado nadie").ToList();

                foreach (var m in ej8)
                {
                    Console.WriteLine($"\tClase: {m.Nombre}// Afiliados: {m.Afiliados}");
                }

            }
        }

        static void Ejercicio9()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //9.Ingresos totales por miembro

                Console.WriteLine();
                Console.WriteLine("9.Ingresos totales por miembro");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej9 = (from m in db.Members
                           join p in db.Payments
                           on m.MemberID equals p.MemberID
                           group p by m.FullName into g
                           select new
                           {
                               Miembro = g.Key,
                               Total = g.Sum(x => x.Amount)

                           }).OrderByDescending(x => x.Total).ToList();

                foreach (var m in ej9)
                {
                    Console.WriteLine($"\tMiembro: {m.Miembro} -> Total gastado:{m.Total}");

                }

            }
        }

        static void Ejercicio10()
        {
            using (DataClasses1DataContext db = new DataClasses1DataContext(Conexion()))
            {
                //10. Entrenadores con ingresos generados por sus clases

                Console.WriteLine();
                Console.WriteLine("10.Entrenadores con ingresos generados por sus clases");
                Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();

                var ej10 = (from t in db.Trainers
                            join c in db.Classes
                            on t.TrainerID equals c.TrainerID
                            join p in db.Payments
                            on c.ClassID equals p.ClassID
                            group p by (t.FirstName + " " + t.LastName) into g
                            select new
                            {
                                Entrenador = g.Key,
                                Ingresos = g.Sum(x => x.Amount)
                            }).OrderByDescending(x => x.Ingresos).ToList();


                foreach (var t in ej10)
                {
                    Console.WriteLine($"\tEntrenador: {t.Entrenador} -> Total generado:{t.Ingresos}");

                }

            }
        }

        private static void printLogo()
        {
           
            Console.WriteLine("                                                 ");
            Console.WriteLine("\t\t\t             e c o F i t n e s s                    ");
            Console.WriteLine("\t\t\t===============================================");
            Console.WriteLine("\t\t\t       Gimnasio sostenible y funcional       ");
            Console.WriteLine("\t\t\t===============================================");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("\t=================================================================================");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Ingresando en la base de datos:");
            Console.WriteLine("================================");
            Console.WriteLine("Consultas del ejercicio:");
            Console.WriteLine("--------------------------------");
            Console.WriteLine();

        }
    }
}
