using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwnd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cadena = ConfigurationManager.ConnectionStrings["NORTHWNDConnectionString"].ConnectionString;

            using (DataClasses1DataContext db = new DataClasses1DataContext(cadena))
            {
                Console.WriteLine();
                Console.WriteLine("-------------- RECUPERAR LOS EMPLEADOS -----------------");

                var empleados = db.Employees.ToList();

                foreach (var e in empleados)
                {
                    Console.WriteLine($"{e.EmployeeID} : {e.FirstName} - {e.LastName}");
                }
                Console.WriteLine();
                Console.WriteLine("-------------- RECUPERAR LOS CLIENTES QUE SEAN DE ESPAÑA -----------------");
                var data = (from c in db.Customers
                            where c.Country == "Spain"
                            select c).ToList();

                foreach (var e in data)
                {
                    Console.WriteLine(e.Country);
                }

                Console.WriteLine();
                Console.WriteLine("-------------- RECUPERAR LOS CLIENTES QUE SEAN DE ESPAÑA )Lambda -----------------");

                var dataLambda = db.Customers
                    .Where(c => c.Country == "Spain").ToList();

                foreach (var e in dataLambda)
                {
                    Console.WriteLine($"{e.CompanyName} - {e.City}");
                }


                Console.WriteLine();
                Console.WriteLine("-------------- RECUPERAR LOS CLIENTES QUE SEAN DE ESPAÑA )Order By -----------------");

                var clientes = (from c in db.Customers
                                where c.Country == "Spain"
                                orderby c.CompanyName, c.ContactName descending
                                select c).ToList();

                foreach (var e in clientes)
                {
                    Console.WriteLine($"{e.CompanyName} - {e.City}");
                }


                Console.WriteLine();
                Console.WriteLine("-------------- RECUPERAR LOS CLIENTES QUE SEAN DE ESPAÑA )Order By con filtrado de nombre y contacto -----------------");

                var clientesFiltrado = (from c in db.Customers
                                        where c.Country == "Spain"
                                        orderby c.CompanyName
                                        select new
                                        {
                                            c.CompanyName,
                                            c.ContactName
                                        }).ToList();

                foreach (var e in clientesFiltrado)
                {
                    Console.WriteLine($"{e.CompanyName} - {e.ContactName}");
                }


                /**
                 ***************************************************** Ejercicios mandados por el profesor ***************************************************************************************** 
                 */


                Console.WriteLine();
                Console.WriteLine("***************** Ejercicios mandados por el profesor ******************");

                Console.WriteLine();
                Console.WriteLine("-------------- Todos los clientes de la Ciudadde Sao Paulo -----------------");

                var saoPaulo = (from c in db.Customers
                                where c.City == "Sao Paulo"
                                select c).ToList();

                var saoPauloLambda = db.Customers
                    .Where(c => c.City == "Sao Paulo").ToList();

                Console.WriteLine("--------------------");
                Console.WriteLine("Consulta normal:");
                Console.WriteLine("--------------------");

                Console.WriteLine();
                foreach (var c in saoPaulo)
                {
                    Console.WriteLine($"{c.CompanyName}");
                }

                Console.WriteLine("--------------------");
                Console.WriteLine("Consulta lambda:");
                Console.WriteLine("--------------------");

                Console.WriteLine();
                foreach (var c in saoPauloLambda)
                {
                    Console.WriteLine($"{c.CompanyName}");
                }


                Console.WriteLine();
                Console.WriteLine("-------------- Nombre + apellido y fechaNAc de empleados de Londres -----------------");

                var segundo = (from e in db.Employees
                               where e.City == "London"
                               select new
                               {
                                   NombreComp = $"{e.FirstName} {e.LastName}",
                                   FechaNAcimiento = Convert.ToDateTime($"{e.BirthDate}").ToShortDateString()
                               }).ToList();

                var segundoLambda = db.Employees
                    .Where(c => c.City == "London")
                    .Select(e => new
                    {
                        NombreComp = $"{e.FirstName} {e.LastName}",
                        FechaNAcimiento = e.BirthDate
                    }).OrderByDescending(e => e.FechaNAcimiento).ToList();

                Console.WriteLine("--------------------");
                Console.WriteLine("Consulta normal:");
                Console.WriteLine("--------------------");
                foreach (var e in segundo)
                {
                    Console.WriteLine($"{e.NombreComp} nació el {e.FechaNAcimiento}");
                }
                Console.WriteLine("--------------------");
                Console.WriteLine("Consulta lambda:");
                Console.WriteLine("--------------------");

                foreach (var e in segundoLambda)
                {
                    Console.WriteLine($"{e.NombreComp} nació el {e.FechaNAcimiento}");
                }


                Console.WriteLine();
                Console.WriteLine("-------------- Nombre y stock de productos cuyo stock sea mayor de 50 -----------------");

                var producto = (from p in db.Products
                                where p.UnitsInStock > 50
                                select new { p.ProductName, p.UnitsInStock }).ToList();

                var productoLambda = db.Products
                    .Where(p => p.UnitsInStock > 50)
                    .Select(b => new
                    {
                        b.ProductName,
                        b.UnitsInStock
                    }).ToList();

                Console.WriteLine("--------------------");
                Console.WriteLine("Consulta normal:");
                Console.WriteLine("--------------------");

                foreach (var e in producto)
                {
                    Console.WriteLine($"{e.ProductName} - {e.UnitsInStock}");
                }
                Console.WriteLine("--------------------");
                Console.WriteLine("Consulta lambda:");
                Console.WriteLine("--------------------");

                foreach (var e in productoLambda)
                {
                    Console.WriteLine($"{e.ProductName} - {e.UnitsInStock}");
                }

                /**
                 ********************************************************************************************************************************************** 
                 */


                //Propiedades Calculadas o de navegacion
                //Son propiedades virtuales generadas automaticamente para poder acceder a las tablas relacionadas.
                Console.WriteLine();
                Console.WriteLine("-------------- Nombre y stock de productos cuyo stock sea mayor de 50 -----------------");
                Console.WriteLine();
                var clientesC = (from c in db.Customers
                                 where c.Country == "Spain"
                                 orderby c.CompanyName
                                 select new
                                 {
                                     ID = c.CustomerID,
                                     Nombre = c.ContactName,
                                     Pais = c.Country,
                                     Total_pedidos = c.Orders.Count() //Se puede contar sobre orders los pedidos de cada cliente
                                 }).ToList();

                foreach (var e in clientesC)
                {
                    Console.WriteLine($"{e.Nombre} : {e.Total_pedidos}");
                }


                //SelectMany:
                //permite devolver desde la segunda tabla el conjunto de elementos que esten realcionados con la primera mediante propiedades de navegacion.
                //SelectMany es igual que JOIN, pero mucho mas sencillo de implementar, por lo que el JOIN de momento se deja...
                Console.WriteLine();
                Console.WriteLine("-------------- Clientes de españa que tengan pedidos (Con SelectMAny) -----------------");
                Console.WriteLine();

                var clientesH = (from c in db.Customers
                                 where c.Country == "Spain"
                                 select c).SelectMany(c => c.Orders) //SelectMany selecciona los pedidos de los clientes que sean de españa
                                .ToList();

                foreach (var e in clientesH)
                {
                    Console.WriteLine($"{e.Customers.CompanyName} - {Convert.ToDateTime(e.OrderDate).ToShortDateString()}");
                    //Con selectMany disponemos directamente de orders y dando un paso atras podemos acceder a customers
                }


                Console.WriteLine();
                Console.WriteLine("-------------- Creando una lista de objetos multiples con SELECT MANY -----------------");
                Console.WriteLine();

                var pedidos2 = (from c in db.Customers
                                where c.Country == "Spain"
                                select c).
                               SelectMany(c => c.Orders)
                               .Select(c => new
                               {
                                   Comercial = $"{c.Employees.FirstName} - {c.Employees.LastName}",
                                   NumPedido = c.OrderID,
                                   FechaPedido = c.OrderDate,
                                   Cliente = c.Customers.CompanyName
                               }).ToList();

                foreach (var e in pedidos2)
                {
                    Console.WriteLine($"{e.Comercial} -- {e.NumPedido} -- {e.FechaPedido} -- {e.Cliente}");
                }


                Console.WriteLine();
                Console.WriteLine("-------------- Ejercicio mandado por el profesor (SelectMany) -----------------");
                Console.WriteLine();

                var pedidosLambda2 = db.Customers
                    .Where(c => c.Country == "Spain")
                    .SelectMany(c => c.Orders)
                    .Select(c => new
                    {
                        Comercial = $"{c.Employees.FirstName} - {c.Employees.LastName}",
                        NumPedido = c.OrderID,
                        FechaPedido = c.OrderDate,
                        Cliente = c.Customers.CompanyName
                    }).ToList();

                foreach (var e in pedidosLambda2)
                {
                    Console.WriteLine($"{e.Comercial} -- {e.NumPedido} -- {e.FechaPedido} -- {e.Cliente}");
                }

                Console.WriteLine();
                Console.WriteLine("--Nombre de la compañia (Customers), nombre del empleado \n y gastos de reparto de los proveedores de Manchester--");
                Console.WriteLine();

                var querySM = db.Products
                    .SelectMany(p => p.Order_Details)
                    .Where(p => p.Products.Suppliers.City == "Manchester") //Se hace el filtro a traves de Prouctos/Proveedores->su ciudad
                    .Select(p => new
                    {
                        Cliente = p.Orders.Customers.CompanyName,
                        Comercial = $"{p.Orders.Employees.FirstName} {p.Orders.Employees.LastName}",
                        Gastos = p.Orders.Freight
                    }).ToList();
                //A traves de variables de navegación vamos accediendo a los valores que necesitamos e introduciendolos en los objetos del Select

                foreach (var e in querySM)
                {
                    Console.WriteLine($" {e.Cliente} - {e.Comercial} - {e.Gastos}");
                }

                /**
                 * COMERCIAL(EMPLOYEE), Nombre de Producto(PRODUCTS), Precio de Pedido(ORDERS_DETAILS),
                 * Cantidad de Pedido(ORDERS_DETAILS) y Fecha de Pedido(ORDERS)
                 * Para todos los pedidos realizados por empleados que vivan en "LONDON"
                 * Ordenados por nombre Empleado, Nombre de Producto, Cantidad descendente
                 */

                Console.WriteLine();
                Console.WriteLine("--Ultimo ejercicio antes del descanso con SelectMany--");
                Console.WriteLine();

                var queryTocho = db.Orders
                    .SelectMany(od => od.Order_Details)
                    .Where(od => od.Orders.Employees.City == "London")
                    .OrderBy(od => od.Orders.Employees.LastName)
                    .ThenBy(od => od.Products.ProductName)
                    .ThenByDescending(od => od.Quantity)
                    .Select(od => new
                    {
                        Comercial = $"{od.Orders.Employees.LastName} {od.Orders.Employees.FirstName}",
                        Producto = od.Products.ProductName,
                        Precio = od.UnitPrice,
                        UnidadesPedidas = od.UnitPrice,
                        FechaPedido = od.Orders.OrderDate.Value.ToShortDateString() //Accedemos al Value para convertirlo a string
                    }).ToList();

                foreach (var e in queryTocho)
                {
                    Console.WriteLine($"{e.Comercial} - {e.Producto} - {e.Precio} - {e.UnidadesPedidas} - {e.FechaPedido}");
                }


                //Empleado y fecha de empleado ordenado por fecha de pedido y apellido de empleado


                Console.WriteLine();
                Console.WriteLine("--Empleado y fecha de empleado ordenado por fecha de pedido y apellido de empleado--");
                Console.WriteLine();

                var queryEmpleados = db.Employees
                    .SelectMany(em => em.Orders)
                    .OrderBy(em => em.OrderDate)
                    .ThenBy(em => em.Employees.LastName)
                    .Select(em => new
                    {
                        Employee = $"{em.Employees.FirstName} {em.Employees.LastName}",
                        Order_Date = Convert.ToDateTime(em.OrderDate).ToShortDateString()
                    }).ToList();


                //Media de las ventas realizadas por un determinado empleado (Importante)

                Console.WriteLine();
                Console.WriteLine("--Media de las ventas realizadas por un determinado empleado--");
                Console.WriteLine();

                var queryMedia = db.Orders
                    .SelectMany(od => od.Order_Details)
                    .Where(od => od.Orders.Employees.FirstName == "Michael" && od.Orders.Employees.LastName == "Suyama")
                    .Select(od => od.Quantity * od.UnitPrice).Average().ToString("#.##");


                //Nombre del comercial, zona comercial y territorio comercial para todos empleados de londres, ordenados descendente por apellido de empleado y ascendente por territorio

                Console.WriteLine();
                Console.WriteLine("--Media de las ventas realizadas por un determinado empleado--");
                Console.WriteLine();

                var QueryFiltroGrande = db.Employees
                    .SelectMany(em => em.EmployeeTerritories)
                    .Where(em => em.Employees.City == "London")
                    .OrderByDescending(em => em.Territories.TerritoryDescription)
                    .Select(em => new
                    {
                        Comercial = $"{em.Employees.LastName} - {em.Employees.FirstName}",
                        Zona = em.Territories.Region.RegionDescription,
                        Territorio = em.Territories.TerritoryDescription
                    }).ToList();

                foreach (var e in QueryFiltroGrande) Console.WriteLine($"{e.Comercial} - {e.Zona} - {e.Territorio}");


                //---------------------------------------------- Vuelta a los JOIN ------------------------------------------------------------

                Console.WriteLine();
                Console.WriteLine("--Sacar el cliente y la fecha de pedido con JOIN--");
                Console.WriteLine();

                var join1 = (from c in db.Customers
                             join o in db.Orders
                             on c.CustomerID equals o.CustomerID
                             select new
                             {
                                 Cliente = c.ContactName,
                                 FechaPedido = o.OrderDate.Value.ToShortDateString(),
                             }).ToList();

                foreach (var e in join1) Console.WriteLine($"{e.Cliente} - {e.FechaPedido}");



                //---------------------------------------------- Variables de agregacion ------------------------------------------------------------
                //SUM() : Suma de la cantidad total de pedidos con su precio 

                Console.WriteLine();
                Console.WriteLine("--Suma de la cantidad total de pedidos con su precio --");
                Console.WriteLine();
                var sumaTotal = (from od in db.Order_Details
                                 where od.OrderID == 10250
                                 select od.Quantity * od.UnitPrice).Sum();

                //Aplicacion que muestre por consola la fecha de pedido entre parentesis el nombre concatenado con el apellido de todos los empleados que
                //hayan realizado algun pedido, ordenado por fecha de pedido y apellido de empleado

                var datos = (from o in db.Orders
                            join em in db.Employees
                            on o.EmployeeID equals em.EmployeeID
                            select new
                            {
                                Fecha_Pedido = Convert.ToDateTime(o.OrderDate).ToShortDateString(),
                                Empleado = $"{em.FirstName} {em.LastName}"
                                
                            })
                            .Distinct().ToList();

                foreach( var e in datos) Console.WriteLine($"{e.Fecha_Pedido} ({e.Empleado})");



                // ********************************************************** Ejemplos con SKIP y DATE ***************************************************

                Console.WriteLine();
                Console.WriteLine("--SKIP y FIRST --");
                Console.WriteLine();

                var dataSkip = (from c in db.Customers
                                select c).Take(10).ToList();

                var dataTake = (from c in db.Customers
                                select c).Skip(30).Take(10).ToList();

                // **********************************************************Ejemplos con Single y First ***************************************************
                //                      IMPORTANTE
                //First devuelve el primer valor. Si no hay devuelve Error
                //Single devuelve el unico valor que haya ( para cuando hay  un unico valor como resultado ( o eso creemos)). Si no hay devuelve error
                //FirstOrDefault: Si no encuentra resultados devuelve 0. Se usa cuando me da igual que se repitan mas de un ejemplo que se cumpla.
                //SingleOrDefault: Devuelve 0 si no hay resultado. Se usa cuando tengo claro que al menos va a encontrar un elemento.



                //Buscar el primer cliente de EEUU que tenga pedidos el mes de mayo de 1998

                Console.WriteLine();
                Console.WriteLine("-- Buscar el primer cliente de EEUU que tenga pedidos el mes de mayo de 1998 --");
                Console.WriteLine();

                var queryFOD = (from c in db.Customers
                                join o in (from t in db.Orders where t.OrderDate.Value.Year == 1998 && t.OrderDate.Value.Month == 5 select t)
                                on c.CustomerID equals o.CustomerID
                                select new
                                {
                                    Cliente = c.CompanyName,
                                    Pais = c.Country,
                                    Fecha_pedido = Convert.ToDateTime(o.OrderDate).ToShortDateString()
                                }).FirstOrDefault(x => x.Pais == "USA");


                // ********************************************************* GROUP BY (Agrupaciones) ***************************************************
                //                    IMPORTANTE
                //Cuando hacemos un Group By es necesario guardar la agrupacion en una variable (into). Para recorrerla, funciona con clave-valor,
                //Por lo que se comporta como un diccionario. Con foreach anidados, primero accedemos a su KEY, y despues en el interno al valor que queramos.
                // Aqui agrupamos por el ProductID, pero podemos agrupar por varios campo a la vez
                //Mirar ejemplos con mas de una agrupacion.
                var agrupacion = (from p in db.Order_Details
                                  group p by p.ProductID into grupo
                                  select grupo).ToList();

                foreach (var grupo in agrupacion) {
                    Console.WriteLine($"El porducto es {grupo.Key}");

                    foreach(var objeto in grupo)
                    {
                        Console.WriteLine($"Pedido Nª: {objeto.OrderID} - Precio {objeto.UnitPrice}");
                    }

                }

                var agrupacionMultiple = (from od in db.Order_Details
                                          join p in db.Products
                                          on od.ProductID equals p.ProductID
                                  group p by new
                                  {
                                      od.OrderID,
                                      p.ProductName
                                  }
                                  into groupon
                                  orderby groupon.Key.ProductName descending
                                  select groupon).ToList();



                // ********************************************************* CRUD (Alta, baja y modificación de elementos ***************************************************
                //                    IMPORTANTE
                //Crear un registro nuevo de empleados: INSERTONSUBMIT - DB.SUBMITCHANGES

                Employees empleadoNuevo = new Employees();
                empleadoNuevo.FirstName = "Javier";
                empleadoNuevo.LastName = "Vazquez";

                db.Employees.InsertOnSubmit(empleadoNuevo);
                db.SubmitChanges();

                var listaempleados = db.Employees.ToList();
                

                Region region = new Region();
                region.RegionID = 22;
                region.RegionDescription = "Vallekas";

                db.Region.InsertOnSubmit(region);
                db.SubmitChanges();


                //Modificación UPDATE

                var empleadoAModificar = db.Employees.SingleOrDefault(e=> e.EmployeeID == 10);
                if(empleadoAModificar != null)
                {
                    empleadoAModificar.City = "Madrid";
                }
                db.SubmitChanges();

                foreach (var emp in listaempleados)
                {
                    Console.WriteLine($"{emp.FirstName}");
                }

                //Borrar datos (DELETE):DeleteOnSubmit(empleadoABorrar) - db.SubmitChanges() para guardar Datos;
                

                var empleadoABorrar = db.Employees.SingleOrDefault(e => e.EmployeeID == 10);
                if(empleadoABorrar != null) {
                    db.Employees.DeleteOnSubmit(empleadoABorrar);
                    db.SubmitChanges();

            }
            Console.ReadKey();
            
        }
    }
}
