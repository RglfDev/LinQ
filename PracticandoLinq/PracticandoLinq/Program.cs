using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PracticandoLinq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cadena = ConfigurationManager.ConnectionStrings["NORTHWNDConnectionString"].ConnectionString;
            using (DataClasses1DataContext db = new DataClasses1DataContext(cadena))
            {

                //1. Listado de Clientes por Ciudad:
                Console.WriteLine();
                Console.WriteLine("*1 y 2. Listado de Clientes por Ciudad ordenadas alfabéticamente:");
                Console.WriteLine("----------------------------------------------");
                var city = db.Customers
                    .OrderBy(e=> e.City)   
                    .ToList();

                foreach (var e in city)
                {
                    Console.WriteLine($"{e.City}: {e.CustomerID} -> {e.CompanyName}");
                }

                //2.Pedidos de un cliente específico introducido por usuario:
                Console.WriteLine();
                Console.WriteLine("1. CustomerId por usuario y listar todos sus pedidos");
                Console.WriteLine("----------------------------------------------");
                string respuesta;
                do
                {
                    Console.Write("Ingresa el número ID del Cliente: ");
                    respuesta = Console.ReadLine();
                    if (respuesta == "")
                    {
                        Console.WriteLine("Debes introducir algo...");
                    }
                } while (respuesta == "");

                var clientes = db.Customers
                    .Where(e => e.CustomerID == respuesta)
                    .SelectMany(e => e.Orders)
                    .Select(e => new
                    {
                        IDPedido = e.OrderID,
                        Fecha_pedido = Convert.ToDateTime(e.OrderDate).ToShortDateString(),
                        Pais_Envio = e.ShipCountry

                    }).ToList();
                if (clientes.Any())
                {
                    foreach (var e in clientes)
                    {
                        Console.WriteLine($"Pedidos del cliente: ID-> {e.IDPedido}, Fecha-> {e.Fecha_pedido}, Pais-> {e.Pais_Envio}");
                    }
                }
                else
                {
                    Console.WriteLine($"No se encontraron pedidos para el cliente con ID '{respuesta}'.");
                }


                    //3.Productos mas vendidos: Consultar la suma de Quantity por producto/Mostrar los 5 productos mas vendidos
                    //con ProductName y TotalVendido.
                Console.WriteLine();
                Console.WriteLine("3-1. Consultar la suma de Quantity por producto");
                Console.WriteLine("----------------------------------------------");

                var sumaProducto = (from p in db.Order_Details
                                    
                                   group p by p.ProductID into grupo
                                   orderby grupo.Key
                                   select new
                                    {
                                        NombreProducto = grupo.Key,
                                        SumaTotal = grupo.Sum(x=> x.Quantity)
                                    }).ToList();

                foreach(var p in sumaProducto)
                {
                    Console.WriteLine($"Producto: {p.NombreProducto}, SumaTotal: {p.SumaTotal}");
                }


                Console.WriteLine();
                Console.WriteLine("3-2. Mostrar los 5 productos mas vendidos");
                Console.WriteLine("----------------------------------------------");

                var sumaProducto2 = (from p in db.Order_Details
                                     group p by p.ProductID into grupo
                                     select new
                                     {
                                         NombreProducto = grupo.Key,
                                         SumaTotal = grupo.Sum(x => x.Quantity)
                                     }).OrderByDescending(x => x.SumaTotal)
                                     .Take(5).ToList();

                Console.WriteLine("Los Top 5 en Ventas: ");

                foreach(var p in sumaProducto2)
                {
                    Console.WriteLine($"Producto: {p.NombreProducto}, SumaTotal: {p.SumaTotal}");
                }

                //4. Ventas por categoria
                //Realiza un JOIN entre products y categories
                //4.1- Mostrar el total de ventas por  categoria (CategoryName, TotalSales)

                Console.WriteLine();
                Console.WriteLine("4.1- Mostrar el total de ventas por  categoria (CategoryName, TotalSales)");
                Console.WriteLine("----------------------------------------------");

                var ventasPorCategoria = (from p in db.Products
                                          join c in db.Categories
                                          on p.CategoryID equals c.CategoryID
                                          group p by p.ProductName into categorias
                                          select new
                                          {
                                              Categoria = categorias.Key,
                                              TotalVentas = categorias.Sum(x => x.UnitsOnOrder)
                                          }).OrderByDescending(b => b.TotalVentas)
                                          .ToList();


                foreach(var  c in ventasPorCategoria)
                {
                    Console.WriteLine($"Categoria: {c.Categoria} -> Ventas: {c.TotalVentas}");
                }


                //5. Empleados y su numero de pedidos
                //Mostrar EmployeeName y cantidad de pedidos que gestiono.


                Console.WriteLine();
                Console.WriteLine("4.2- Empleados y su numero de pedidos");
                Console.WriteLine("----------------------------------------------");

                var empleadosPedidos = (from o in db.Orders
                                        group o by new { o.Employees.FirstName, o.Employees.LastName } into grupo
                                        select new
                                        {
                                            NombreEmpleado = $"{grupo.Key.FirstName} {grupo.Key.LastName}",
                                            CantidadPedidos = grupo.Count()
                                        }).OrderByDescending(t=>t.CantidadPedidos)
                                        .ToList();

                foreach(var  o in empleadosPedidos)
                {
                    Console.WriteLine($" Nombre: {o.NombreEmpleado} -> TotalPedidos: {o.CantidadPedidos}");
                }

                //5. Buscar los pedidos enviados a USA en el año 1997 y mostrar OrderID, CustomerId, EmployeeID, OrderDate
                Console.WriteLine();
                Console.WriteLine("5. - Buscar los pedidos enviados a USA en el año 1997 y mostrar OrderID, CustomerId, EmployeeID, OrderDate");
                Console.WriteLine("----------------------------------------------");
                var pedidosFecha = (from o in db.Orders
                                   where o.OrderDate.Value.Year == 1997 && o.ShipCountry =="USA"
                                   orderby o.OrderID
                                   select  new
                                    {
                                        NumPedido = o.OrderID,
                                        NumCliente = o.CustomerID,
                                        NumEmple = o.EmployeeID,
                                        Fecha = Convert.ToDateTime(o.OrderDate).ToShortDateString()
                                    }).ToList();



                foreach (var o in pedidosFecha)
                {
                    Console.WriteLine($"Nº de pedido: {o.NumPedido} - Nº Cliente: {o.NumCliente}" +
                        $" - Nº Empleado: {o.NumEmple} - Fecha de pedido: {o.Fecha}");
                }



                Console.ReadKey();

            }

        }
    }
}
