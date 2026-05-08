namespace Compilador
{
    public class MatrizTransicion
    {
        private enum Col
        {
            Letra, Digito, Punto, Igual, Mayor, Menor, Slash, Simb, Otro
        }

        private static readonly int[,] _tabla =
        {
            //  Letra  Dig   Punto  Igual  Mayor  Menor  Slash  Simb   Otro
          
            {   1,     2,    4,     5,     6,     7,     8,     4,     -1  }, // 0 inicio
            {   1,     1,    -1,    -1,    -1,    -1,    -1,    -1,    -1  }, // 1 id
            {   -1,    2,    3,     -1,    -1,    -1,    -1,    -1,    -1  }, // 2 entero
            {   -1,    3,    -1,    -1,    -1,    -1,    -1,    -1,    -1  }, // 3 real
            {   -1,    -1,   -1,    -1,    -1,    -1,    -1,    -1,    -1  }, // 4 símbolo simple
            {   -1,    -1,   -1,    -1,    -1,    -1,    -1,    -1,    -1  }, // 5 '=' / '=='
            {   -1,    -1,   -1,    -1,    -1,    -1,    -1,    -1,    -1  }, // 6 '>' / '>='
            {   -1,    -1,   -1,    -1,    -1,    -1,    -1,    -1,    -1  }, // 7 '<' / '<='
            {   -1,    -1,   -1,    -1,    -1,    -1,    9,     -1,    -1  }, // 8 '/' / '//'
            {   -1,    -1,   -1,    -1,    -1,    -1,    -1,    -1,    -1  }, // 9 comentario
        };

        public int ObtenerSiguienteEstado(int estado, char c)
        {
            if (estado < 0 || estado >= _tabla.GetLength(0)) return -1;
            return _tabla[estado, (int)GetCol(c)];
        }

        private static Col GetCol(char c)
        {
            if (char.IsLetter(c) || c == '_') return Col.Letra;
            if (char.IsDigit(c)) return Col.Digito;
            if (c == '.') return Col.Punto;
            if (c == '=') return Col.Igual;
            if (c == '>') return Col.Mayor;
            if (c == '<') return Col.Menor;
            if (c == '/') return Col.Slash;
            if (";(){},:+-*'.".Contains(c)) return Col.Simb;
            return Col.Otro;
        }

        public static int CodigoSimboloSimple(char c) => c switch
        {
            ';' => 301,
            '(' => 302,
            ')' => 303,
            '{' => 311,
            '}' => 312,
            ',' => 313,
            ':' => 314,
            '+' => 315,
            '-' => 316,
            '*' => 317,
            '\'' => 310,
            '.'  => 319,
            _ => 500
        };

        public static string NombreSimboloSimple(char c) => c switch
        {
            ';' => "PUNTOYCOMA",
            '(' => "PAREN_IZQ",
            ')' => "PAREN_DER",
            '{' => "LLAVE_IZQ",
            '}' => "LLAVE_DER",
            ',' => "COMA",
            ':' => "DOS_PUNTOS",
            '+' => "SUMA",
            '-' => "RESTA",
            '*' => "MULT",
            '\'' => "COMILLA",
            '.' => "PUNTO",
            _ => "DESCONOCIDO"
        };
    }
}