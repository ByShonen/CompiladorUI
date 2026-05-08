namespace Compilador
{
    public class AnalizadorLexico
    {
        private readonly MatrizTransicion _matriz = new();

        public ResultadoLexico Analizar(CodigoFuente codigo)
        {
            var resultado = new ResultadoLexico();
            for (int i = 1; i <= codigo.TotalLineas(); i++)
                ProcesarLinea(codigo.ObtenerLinea(i), i, resultado);
            return resultado;
        }

        private void ProcesarLinea(string linea, int nroLinea, ResultadoLexico resultado)
        {
            int i = 0;
            while (i < linea.Length)
            {
                char c = linea[i];

                if (char.IsWhiteSpace(c)) { i++; continue; }

                int estado = _matriz.ObtenerSiguienteEstado(0, c);

                // Identificador / Palabra reservada
                if (estado == 1)
                {
                    string lexema = "";
                    while (i < linea.Length && _matriz.ObtenerSiguienteEstado(1, linea[i]) == 1)
                        lexema += linea[i++];
                    resultado.Tokens.Add(new Token(
                        PalabrasReservadas.ObtenerTipo(lexema),
                        lexema, nroLinea,
                        PalabrasReservadas.ObtenerCodigo(lexema)));
                    continue;
                }

                // Número entero o real
                if (estado == 2)
                {
                    string lexema = "";
                    int est = 2;
                    while (i < linea.Length)
                    {
                        int sig = _matriz.ObtenerSiguienteEstado(est, linea[i]);
                        if (sig == -1) break;
                        est = sig;
                        lexema += linea[i++];
                    }
                    resultado.Tokens.Add(new Token(
                        est == 3 ? "NUM_REAL" : "NUM_INT",
                        lexema, nroLinea,
                        est == 3 ? 201 : 200));
                    continue;
                }

                // ':=' operador de asignación Pascal
                if (c == ':' && i + 1 < linea.Length && linea[i + 1] == '=')
                {
                    resultado.Tokens.Add(new Token("ASIGNACION_PASCAL", ":=", nroLinea, 320));
                    i += 2;
                    continue;
                }

                // Símbolo simple
                if (estado == 4)
                {
                    resultado.Tokens.Add(new Token(
                        MatrizTransicion.NombreSimboloSimple(c),
                        c.ToString(), nroLinea,
                        MatrizTransicion.CodigoSimboloSimple(c)));
                    i++;
                    continue;
                }

                // '=' o '=='
                if (estado == 5)
                {
                    i++;
                    if (i < linea.Length && linea[i] == '=')
                    { resultado.Tokens.Add(new Token("IGUAL_IGUAL", "==", nroLinea, 305)); i++; }
                    else
                    { resultado.Tokens.Add(new Token("ASIGNACION", "=", nroLinea, 304)); }
                    continue;
                }

                // '>' o '>='
                if (estado == 6)
                {
                    i++;
                    if (i < linea.Length && linea[i] == '=')
                    { resultado.Tokens.Add(new Token("MAYOR_IGUAL", ">=", nroLinea, 307)); i++; }
                    else
                    { resultado.Tokens.Add(new Token("MAYOR", ">", nroLinea, 306)); }
                    continue;
                }

                // '<' o '<='
                if (estado == 7)
                {
                    i++;
                    if (i < linea.Length && linea[i] == '=')
                    { resultado.Tokens.Add(new Token("MENOR_IGUAL", "<=", nroLinea, 309)); i++; }
                    else
                    { resultado.Tokens.Add(new Token("MENOR", "<", nroLinea, 308)); }
                    continue;
                }

                // '/' o comentario '//'
                if (estado == 8)
                {
                    i++;
                    if (i < linea.Length && _matriz.ObtenerSiguienteEstado(8, linea[i]) == 9)
                    {
                        resultado.Tokens.Add(new Token("COMENTARIO", "//" + linea[i..], nroLinea, 400));
                        break; // ignorar resto de la línea
                    }
                    else
                    { resultado.Tokens.Add(new Token("DIV", "/", nroLinea, 318)); }
                    continue;
                }

                // Carácter no reconocido
                resultado.Errores.Add($"Error léxico: carácter '{c}' no reconocido en línea {nroLinea}");
                i++;
            }
        }
    }
}