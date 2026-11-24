using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01___Aerol_ineas_Argentinas
{
    class Program
    {
        static void Main(string[] args)
        {
            int recaudacion = 0;
            int totalAsientos = 0;
            int importePromedio = 0;
            int mayor = 0;
            int indice = 0;
            int mayorIndice = 0;
            int compras200 = 0;
            int porcentajeCompras = 0;
            //Array
            Compra[] registros = new Compra[2];
            for (int i = 0; i < registros.Length; i++)
            {
                Console.Write("Ingrese el codigo unico de la compra: ");
                int codigoIngresado = int.Parse(Console.ReadLine());
                Console.Write("Ingrese el nombre del comprador: ");
                string nombreIngresado = Console.ReadLine();
                Console.Write("Ingrese el destino del viaje: ");
                string destinoIngresado = Console.ReadLine();
                Console.Write("Ingrese el precio individual de cada pasaje: ");
                int precioIngresado = int.Parse(Console.ReadLine());
                Console.Write("Ingrese la cantidad de asientos adquiridos: ");
                int asientosIngresado = int.Parse(Console.ReadLine());
                registros[i] = new Compra(codigoIngresado, nombreIngresado, destinoIngresado, precioIngresado, asientosIngresado);
                Console.Clear();
            }
            //Recaudacion total / asientos vendidos / cantidad de compras mayores a 200000
            for (int i = 0; i < registros.Length; i++)
            {
                recaudacion += registros[i].importeTotal();

                totalAsientos += registros[i].getAsientos();

                if (registros[i].importeTotal() > 200000)
                {
                    compras200++;
                }
            }
            //importe promedio
            importePromedio = recaudacion / registros.Length;
            //mayor importe
            for (int i = 0; i < registros.Length; i++)
            {
                if (registros[i].importeTotal() > mayor)
                {
                    mayor = registros[i].importeTotal();
                    mayorIndice = indice;
                }
                indice++;
            }
            //porcentaje de compras superiores a 200000
            porcentajeCompras = compras200 / registros.Length * 100;

            //Presentacion de resultados
            for (int i = 0; i < registros.Length; i++)
            {
                registros[i].mostrarInformacion();
                Console.WriteLine();
            }
            Console.WriteLine(registros[mayorIndice].getNombre());
            Console.WriteLine(registros[mayorIndice].getDestino());
            Console.ReadKey();
        }
    }
    class Compra
    {
        //ATRIBUTOS
        private int codigo;
        private string nombre;
        private string destino;
        private int precio;
        private int asientos;

        //CONSTRUCTOR
        public Compra(int codigo, string nombre, string destino, int precio, int asientos)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.destino = destino;
            this.precio = precio;
            this.asientos = asientos;
        }

        //MÉTODOS
        public int importeTotal()
        {
            return precio * asientos;
        }

        public void mostrarInformacion()
        {
            Console.WriteLine("Código único de operación: " + codigo);
            Console.WriteLine("Nombre del pasajero que realiza la compra: " + nombre);
            Console.WriteLine("Destino del viaje: " + destino);
            Console.WriteLine("Precio individual de cada pasaje: " + precio);
            Console.WriteLine("Cantidad de asientos adquiridos: " + asientos);
            Console.WriteLine("Importe total de la compra: " + importeTotal());
        }

        public int getCodigo()
        {
            return codigo;
        }
        public string getNombre()
        {
            return nombre;
        }
        public string getDestino()
        {
            return destino;
        }
        public int getPrecio()
        {
            return precio;
        }
        public int getAsientos()
        {
            return codigo;
        }
    }
}