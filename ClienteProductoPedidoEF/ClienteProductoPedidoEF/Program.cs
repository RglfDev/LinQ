using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ClienteProductoPedidoEF
{
    internal class Program
    {

        public static class DataSeeder
        {
            public static void Seed(Model1Container context)
            {
                // === Productos ===
                if (!context.Productos.Any())
                {
                    context.Productos.Add(new Productos { ProductName = "Laptop Dell XPS 13", UnitPrice = 1200 });
                    context.Productos.Add(new Productos { ProductName = "iPhone 15", UnitPrice = 999 });
                    context.Productos.Add(new Productos { ProductName = "Smartwatch Samsung", UnitPrice = 299 });
                    context.Productos.Add(new Productos { ProductName = "Auriculares Sony WH-1000XM5", UnitPrice = 399 });
                    context.SaveChanges();
                }
                // === Clientes ===
                if (!context.Clientes.Any())
                {
                    context.Clientes.Add(new Clientes { CompanyName = "Tech Solutions", Address = "123 Main Street, New York", Phone = "+1-555-1001" });
                    context.Clientes.Add(new Clientes { CompanyName = "Innovatech Corp", Address = "742 Evergreen Terrace, Springfield", Phone = "+1-555-2002" });
                    context.Clientes.Add(new Clientes { CompanyName = "Global Traders", Address = "99 Market Road, San Francisco", Phone = "+1-555-3003" });
                    context.SaveChanges();
                }
                // === Pedidos ===
                if (!context.Orders.Any())
                {
                    // Recuperar las entidades para usar sus IDs y referencias
                    var products = context.Productos.ToList();
                    var clients = context.Clientes.ToList();
                    var laptop = products.First(p => p.ProductName.Contains("Laptop"));
                    var iphone = products.First(p => p.ProductName.Contains("iPhone"));
                    var smartwatch = products.First(p => p.ProductName.Contains("Smartwatch"));
                    var auriculares = products.First(p => p.ProductName.Contains("Auriculares"));
                    var techSolutions = clients.First(c => c.CompanyName == "Tech Solutions");
                    var innovatech = clients.First(c => c.CompanyName == "Innovatech Corp");
                    var globalTraders = clients.First(c => c.CompanyName == "Global Traders");
                    // Crear órdenes con FK + navegación
                    var orders = new List<Orders>
{
    new Orders { Quantity = 3, Client = techSolutions.Id_Client, Product = laptop.Id_Product, Clientes = techSolutions, Productos = laptop },
    new Orders { Quantity = 5, Client = techSolutions.Id_Client, Product = auriculares.Id_Product, Clientes = techSolutions, Productos = auriculares },
    new Orders { Quantity = 2, Client = innovatech.Id_Client, Product = iphone.Id_Product, Clientes = innovatech, Productos = iphone },
    new Orders { Quantity = 10, Client = globalTraders.Id_Client, Product = smartwatch.Id_Product, Clientes = globalTraders, Productos = smartwatch }
};
                    context.Orders.AddRange(orders);
                    context.SaveChanges();
                }
            }
        }

        static void CargarDatos()
        {
            using (var context = new Model1Container())
            {
                DataSeeder.Seed(context);

                Console.WriteLine("Datos Cargados correctamente...");
                Console.WriteLine("Comprueba la base de datos");

            }
        }

        static void Main(string[] args)
        {

            //Consultas

            VerClientes();
            VerPedidos();
            Productos_Mas_500();
            Clientes_con_Pedidos();
            Total_Pedidos_Cliente();
            Total_por_Cliente();
            Producto_mas_vendido();

            Console.ReadKey();
        }

        private static void Producto_mas_vendido()
        {
            using (var context = new Model1Container())
            {

                var query = (from o in context.Orders
                             join p in context.Productos
                             on o.Product equals p.Id_Product
                             group new { o, p } by p.ProductName into g
                             select new
                             {
                                 Producto = g.Key,
                                 Cantidad = g.Sum(x => x.o.Quantity)
                             }).OrderByDescending(x => x.Cantidad).FirstOrDefault();

            }
        }

        private static void Total_por_Cliente()
        {
            using (var context = new Model1Container())
            {

                var query = (from o in context.Orders
                             join c in context.Clientes on o.Client equals c.Id_Client
                             join p in context.Productos on o.Product equals p.Id_Product
                             group new { o, p } by c.CompanyName into g
                             select new
                             {
                                 Cliente = g.Key,
                                 Total = g.Sum(x => x.o.Quantity * x.p.UnitPrice)
                             }).ToList();

            }
        }

        private static void Total_Pedidos_Cliente()
        {
            using (var context = new Model1Container())
            {

                var query = (from o in context.Orders
                            group o by o.Client into g
                            select new
                            {
                                NumeroCliente = g.Key,
                                Total = g.Sum(x =>  x.Quantity)
                            }).ToList();

            }
        }

        private static void Clientes_con_Pedidos()
        {
            using (var context = new Model1Container())
            {

                var query = (from c in context.Clientes
                             join o in context.Orders
                             on c.Id_Client equals o.Client
                             select c.CompanyName).Distinct().ToList();

            }
        }

        private static void Productos_Mas_500()
        {
            using (var context = new Model1Container())
            {
               
                var query = (from p in context.Productos
                            where p.UnitPrice > 500
                            select p).ToList();

            }
        }

        private static void VerPedidos()
        { //Listado de pedidos con nombre de producto, cantidad agrupados por cliente
            using (var context = new Model1Container())
            {
                var agrupacion = (from od in context.Orders
                                 group od by od.Clientes.CompanyName into grupo
                                 orderby grupo.Key descending
                                 select grupo).ToList();
            }

        }

        private static void VerClientes()
        {
            //Listado de clientes

            using (var context = new Model1Container())
            {

                var data = context.Clientes
                    .Select(c => new
                    {
                        CLIENTE = c.CompanyName,
                        DIRECCION = c.Address,
                        TELEFONO = c.Phone,
                    }).ToList();
            }
        }
    }
}
