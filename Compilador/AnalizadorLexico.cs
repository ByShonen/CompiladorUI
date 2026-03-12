using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class AnalizadorLexico
    {
        public ResultadoLexico Analizar(CodigoFuente codigo)
        {
            ResultadoLexico resultado = new ResultadoLexico();

            int totalLineas = codigo.TotalLineas();

            for (int i = 1; i <= totalLineas; i++)
            {
                string linea = codigo.ObtenerLinea(i);
                ProcesarLinea(linea, i, resultado);
            }

            return resultado;
        }

        private void ProcesarLinea(string linea, int numeroLinea, ResultadoLexico resultado)
        {
            string palabra = "";

            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];

                if (char.IsLetter(c))
                {
                    palabra += c;

                    while (i + 1 < linea.Length &&
                          (char.IsLetterOrDigit(linea[i + 1])))
                    {
                        i++;
                        palabra += linea[i];
                    }

                    string tipo = PalabrasReservadas.ObtenerTipo(palabra);

                    resultado.Tokens.Add(new Token(tipo, palabra, numeroLinea));

                    palabra = "";
                }

                else if (char.IsDigit(c))
                {
                    palabra += c;

                    while (i + 1 < linea.Length && char.IsDigit(linea[i + 1]))
                    {
                        i++;
                        palabra += linea[i];
                    }

                    resultado.Tokens.Add(new Token("NUM_INT", palabra, numeroLinea));

                    palabra = "";
                }

                else if (";=+-*/><:(){},".Contains(c))
                {
                    resultado.Tokens.Add(new Token("SIMBOLO", c.ToString(), numeroLinea));
                }
            }
        }

    }
}
