using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class PalabrasReservadas
    {
        private static Dictionary<string, string> reservadas =
        new Dictionary<string, string>()
        {
    {"var","VAR"},
    {"int","INT"},
    {"float","FLOAT"},
    {"print","PRINT"}
        
    };

        public static string ObtenerTipo(string lexema)
        {
            if (reservadas.ContainsKey(lexema))
                return reservadas[lexema];

            return "ID";
        }
    }
}
