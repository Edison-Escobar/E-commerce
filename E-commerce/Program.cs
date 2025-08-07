


using E_commerce.Procesos;
using static E_commerce.Procesos.PagoConTarejeta;

var libro = new ProductoFisico("Libro C#", 150.00, "Educación", 10.00);
var juego = new ProductoDigital("Juego Steam", 200.00, "Entretenimiento", 15.00);
var Telefono = new ProductoFisico("Iphone 15", 10000.58, "Tecnologia", 30.00);

var carrito = new Carrito();
carrito.AgregarProductos(libro);
carrito.AgregarProductos(juego);

var cliente = new Clientes("Edison Escobar", "edison@email.com");

IPago metodoPago = new PagoConTarejeta(500);

var orden = new Orden(carrito, cliente, metodoPago);

orden.MostrarResumen();
orden.Confirmar();
orden.Cancelar();
