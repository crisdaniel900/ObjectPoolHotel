using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectPool
{
    public class Cuarto
    {
        public int Numero { get; private set; }
        public string Estado { get; private set; } // "Sucio", "Limpio", "En uso"

        public Cuarto(int numero)
        {
            Numero = numero;
            Estado = "Limpio";
        }

        public void EnUso()
        {
            Estado = "En uso";
        }

        public void Sucio()
        {
            Estado = "Sucio";
        }

        public void Limpiar()
        {
            Estado = "Limpio";
        }
    }
}
