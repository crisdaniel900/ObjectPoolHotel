using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectPool
{
    internal class ObjectPoolHotel
    {
        public class PoolCuartos
        {
            private Queue<Cuarto> cuartosDisponibles = new Queue<Cuarto>();
            private int maximoCuartos;

            // Constructor que inicializa el pool con cuartos limpios disponibles
            public PoolCuartos(int maximo)
            {
                maximoCuartos = maximo;

                for (int i = 1; i <= maximo; i++)
                {
                    cuartosDisponibles.Enqueue(new Cuarto(i)); // Creamos cuartos limpios
                }
            }

            // Método que asigna un cuarto disponible a un huésped (lo pone "en uso")
            public Cuarto AsignarCuarto()
            {
                if (cuartosDisponibles.Count > 0)
                {
                    Cuarto c = cuartosDisponibles.Dequeue();
                    c.EnUso();
                    Console.WriteLine($" El cuarto {c.Numero} ha sido asignado a un huésped (ahora está en uso).");
                    return c;
                }
                else
                {
                    Console.WriteLine(" No hay cuartos limpios disponibles en este momento.");
                    return null;
                }
            }

            // Método que libera un cuarto (lo marca como sucio)
            public void LiberarCuarto(Cuarto c)
            {
                c.Sucio();
                Console.WriteLine($" El cuarto {c.Numero} ha sido desocupado y está sucio.");
            }

            // Método que limpia un cuarto y lo vuelve a agregar al pool
            public void LimpiarCuarto(Cuarto c)
            {
                if (cuartosDisponibles.Count < maximoCuartos)
                {
                    c.Limpiar();
                    cuartosDisponibles.Enqueue(c);
                    Console.WriteLine($" El cuarto {c.Numero} ha sido limpiado y ahora está disponible nuevamente.");
                }
                else
                {
                    Console.WriteLine(" Todos los cuartos ya están en el pool, no se puede agregar más.");
                }
            }

        }
    }
}
