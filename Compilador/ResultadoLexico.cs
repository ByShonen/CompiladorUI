using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class ResultadoLexico
    {
        public List<Token> Tokens { get; set; } = new List<Token>();
        public List<string> Errores { get; set; } = new List<string>();
    }
}
