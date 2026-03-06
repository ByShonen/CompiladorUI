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
            string[] partes = linea.Split(' ');

            foreach (string palabra in partes)
            {
                if (string.IsNullOrWhiteSpace(palabra))
                    continue;

                string tipo = PalabrasReservadas.ObtenerTipo(palabra);

                Token token = new Token(tipo, palabra, numeroLinea);

                resultado.Tokens.Add(token);
            }
        }
    }
}
