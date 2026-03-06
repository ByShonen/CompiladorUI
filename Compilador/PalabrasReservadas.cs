using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class PalabrasReservadas
    {
        private static Dictionary<string, string> reservadas = new Dictionary<string, string>()
    {
        {"if","IF"},
        {"else","ELSE"},
        {"while","WHILE"},
        {"int","INT"},
        {"float","FLOAT"}
    };

        public static string ObtenerTipo(string lexema)
        {
            if (reservadas.ContainsKey(lexema))
                return reservadas[lexema];

            return "ID";
        }
    }
}
