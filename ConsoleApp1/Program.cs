namespace TiendaAna //Definimos el nombre del proyecto.
{
    class Program
    {
        //Agragamos por medio de las listas, los principales, productos, precios y su stock.
        static List<string> productos = new List<string> { "Galletas", "Bombones", "Nucita", "Chicles" };
        static List<double> precios = new List<double> { 2000, 600, 1500, 200 };
        static List<int> stock = new List<int> { 50, 50, 50, 50 };

        //Esta variable va guardando lo que el usuario compre (nombre del producto + cantidad).
        static List<string> historial = new List<string>();
        
        //Esta variable acumula el valor total de la compra del usuario.
        static double totalCompra = 0;

        //Definimos un flujo para nuestro programa de consola en la rama Main.
        static void Main(string[] args)
        {
            MostrarBienvenida();
            IniciarCompras();
            MostrarTicketFinal();
        }

        // Definimos una variable que se encargue de dar un saludo al usurio.
        static void MostrarBienvenida()
        {
            Console.WriteLine("Bienvenido a la Tienda de Ana!");
        }

        // Esta variable controla todo el proceso de compras.
        static void IniciarCompras()
        {
            bool seguir = true;  //Si la respuesta del usuario es true,el cliente puede seguir comprando.

            while (seguir) //Bucle que solamente para caundo el cliente diga que quiere parar.
            {
                MostrarProductos();  //Lista de productos disponibles.
                ProcesarCompra(); //Elegir producto, catidad y validacion de compra.

                seguir = PreguntarSeguirComprando();  //Pregunt al usuario si desea seguir comprando.
            }
        }

        //Esta variable es la encargada de mostrar en pantalla todos los productos disponobles, precio y stock.
        static void MostrarProductos()
        {
            Console.WriteLine("\nMis productos:");  //Muesta en pantalla el titulo de la seleccion de productos.
            for (int i = 0; i < productos.Count; i++)  //Creamos un ciclo For para recorre la lista de los productos.
            {
                Console.WriteLine($"Nombre: {productos[i]} | Precio: {precios[i]} | Stock: {stock[i]}");//Monstramos el nombre del producto, precio y unidades disponibles.
            }
        }

        //Variable encargada de procesar la compra.
        static void ProcesarCompra()
        {
            Console.WriteLine("\n¿Qué producto deseas comprar?"); // Preguntamos que comprar el usuario.
            string producto = Console.ReadLine().ToLower(); //Guardamos en minuscula lo que quiere el usuario.

            int indice = BuscarProducto(producto); // Buscamos si existe el indice el producto. si no existe devuelve -1.

            if (indice != -1) // SI el producto existe en la lista.
            {
                ComprarProducto(indice); //Llamamos a la variable que se encarga de gestionar el producto.
            }
            else
            {
                Console.WriteLine("Producto no encontrado :(."); // Si no existe el producto, error.
            }
        }

        // Esta variable busca dentro de los productos el nombre que el cliente escribio.
        static int BuscarProducto(string producto) 
        {
            for (int i = 0; i < productos.Count; i++) //Recorremos la lista de los productos con un For.
            {
                if (producto == productos[i].ToLower()) //Compramos lo que escribio el usuario.
                {
                    return i; // Si hay coincidencia, devolvemos la posición (índice) del producto.
                }
            }
            return -1; //Si no se encontró el producto, devolvemos -1.
        }

        // Esta variable es la encargada de completar la compra del producto.
        static void ComprarProducto(int i)
        {
            Console.WriteLine("¿Cuántas unidades deseas comprar?"); // Preguntamos al usuario cuántas unidades desea comprar.
            int cantidad = int.Parse(Console.ReadLine()); // Convertimos la entrada del usuario (texto) a un número entero.

            if (stock[i] >= cantidad) // Verificamos si la cantidad solicitada está disponible en el stock.
            {
                stock[i] -= cantidad;  // Descontamos del inventario las unidades compradas.
                double subtotal = precios[i] * cantidad;  // Calculamos el subtotal (precio del producto * cantidad).
                totalCompra += subtotal; // Sumamos el subtotal al total acumulado de la compra.

                historial.Add($"{cantidad} x {productos[i]} = {subtotal}");  // Registramos la compra en el historial (para mostrarlo al final en el ticket).

                Console.WriteLine("Producto adquirido :) !"); //Mensaje de que la compra fue exitosa.
            }
            else
            {
                Console.WriteLine("No hay suficiente stock :(."); //Si no hay suficiente stock error.
                Console.WriteLine($"Disponibilidad actual: {stock[i]} unidades.");
            }
        }

        //Esta variable se encarga de preguntar al cliente si quiere seguir comprando.
        static bool PreguntarSeguirComprando()
        {
            Console.WriteLine("\n¿Deseas seguir comprando? si/no:");
            string respuesta = Console.ReadLine().ToLower();

            return respuesta == "si";
        }

        // Esta variable es la encargada de mostrar el resumen de toda la compra realizada por el usurio.
        static void MostrarTicketFinal()
        {
            Console.WriteLine("\nHistorial de compras:"); //titulo del historial de comopras.
            foreach (var item in historial) // Recorremos y mostramos cada compra registrada en la lista historial.
            {
                Console.WriteLine(item);
            }

            double descuento = CalcularDescuento(totalCompra); // Calculamos si aplica algún descuento según el total de la compra.
            double totalFinal = totalCompra - descuento; // Restamos el descuento al total de la compra para obtener el valor final.

            if (descuento > 0)  // Si hubo descuento, lo mostramos en pantalla.
            {
                Console.WriteLine($"\nDescuento aplicado: {descuento}");
            }

            Console.WriteLine($"Total a pagar: {totalFinal}"); // Mostramos el total final a pagar (con o sin descuento).
            Console.WriteLine("\n¡Gracias por comprar en la tienda de Ana!");
        }

        // Esta variable recibe el total de la compra y calcula si aplica un descuento.
        static double CalcularDescuento(double total)
        {
            if (total > 20000) return total * 0.20; // Si la compra supera los 20.000, aplica el 20% de descuento.
            else if (total > 10000) return total * 0.10; // Si la compra supera los 10.000 (pero no pasa de 20.000), aplica el 10% de descuento.
            else return 0;  // Si no cumple ninguna condición, no hay descuento
        }
    }
}