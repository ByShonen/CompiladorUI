using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class CodigoFuente
    {
        private List<string> lineas;

        public CodigoFuente(string texto)
        {
            texto = texto.Replace("\r\n", "\n");
            lineas = new List<string>(texto.Split('\n'));
        }

        public int TotalLineas()
        {
            return lineas.Count;
        }

        public string ObtenerLinea(int numero)
        {
            if (numero >= 1 && numero <= lineas.Count)
                return lineas[numero - 1];

            return string.Empty;
        }

        public IEnumerable<string> ObtenerTodas()
        {
            return lineas;
        }
    }
}
