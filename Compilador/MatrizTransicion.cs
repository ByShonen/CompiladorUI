using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
   public class MatrizTransicion
    {
        public int ObtenerSiguienteEstado(int estado, char c)
        {
            if (char.IsLetter(c))
                return 1;

            if (char.IsDigit(c))
                return 2;

            if (c == '+')
                return 3;

            return -1;
        }
    }
}
