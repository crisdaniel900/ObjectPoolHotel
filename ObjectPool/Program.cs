using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ObjectPool.ObjectPoolHotel;

namespace ObjectPool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PoolCuartos pool = new PoolCuartos(3);

            // Asignar cuartos
            Cuarto cuarto1 = pool.AsignarCuarto();
            Cuarto cuarto2 = pool.AsignarCuarto();

            // Liberar uno (queda sucio)
            pool.LiberarCuarto(cuarto1);

            // Limpiar ese cuarto y regresarlo al pool
            pool.LimpiarCuarto(cuarto1);

            // Asignar otro cuarto (ya hay uno libre)
            Cuarto cuarto3 = pool.AsignarCuarto();

            // Intentar asignar más de los que hay
            pool.AsignarCuarto();
            pool.AsignarCuarto(); // Este ya no podrá asignarse
            Console.WriteLine();
            Console.ReadKey();

        }
    }
}
