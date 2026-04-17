using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class AnalizadorSintactico
    {
        // ── Lista de tokens y posición actual ────────────────────────────
        private List<Token> _tokens = new List<Token>();
        private int _posicionActual;
        private Token _tokenActual = null;
        public List<string> Errores = new List<string>();

        // ── Constantes de tokens ─────────────────────────────────────────
        private const int TKN_ID = 100;
        private const int TKN_VAR = 101;
        private const int TKN_INT = 102;
        private const int TKN_FLOAT = 103;
        private const int TKN_PRINT = 104;
        private const int TKN_IF = 105;
        private const int TKN_ELSE = 106;
        private const int TKN_WHILE = 107;
        private const int TKN_ENTERO = 200;
        private const int TKN_REAL = 202;
        private const int TKN_COMENTARIO = 400;

        // Símbolos
        private const int TKN_PUNTOYCOMA = 301;
        private const int TKN_PAREN_IZQ = 302;
        private const int TKN_PAREN_DER = 303;
        private const int TKN_ASIGNACION = 304;
        private const int TKN_IGUAL_IGUAL = 305;
        private const int TKN_MAYOR = 306;
        private const int TKN_MAYOR_IGUAL = 307;
        private const int TKN_MENOR = 308;
        private const int TKN_MENOR_IGUAL = 309;
        private const int TKN_COMILLA = 310;
        private const int TKN_LLAVE_IZQ = 311;
        private const int TKN_LLAVE_DER = 312;
        private const int TKN_COMA = 313;
        private const int TKN_DOS_PUNTOS = 314;
        private const int TKN_SUMA = 315;
        private const int TKN_RESTA = 316;
        private const int TKN_MULT = 317;
        private const int TKN_DIV = 318;

        // ── Punto de entrada ─────────────────────────────────────────────
        public void Parse(List<Token> tokensTotales)
        {
            // Filtrar comentarios
            _tokens = tokensTotales
                .Where(t => t.Codigo != TKN_COMENTARIO)
                .ToList();

            _posicionActual = 0;
            _tokenActual = _tokens.Count > 0 ? _tokens[0] : null;

            try
            {
                ParsePrograma();
            }
            catch (Exception ex)
            {
                Errores.Add("Error sintáctico: " + ex.Message);
            }
        }

        // ── Avanzar al siguiente token ───────────────────────────────────
        private void Avanzar()
        {
            _posicionActual++;
            _tokenActual = _posicionActual < _tokens.Count
                ? _tokens[_posicionActual]
                : null;
        }

        // ── Validar por tipo ─────────────────────────────────────────────
        private void MatchTipo(int tipoEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Codigo == tipoEsperado)
                Avanzar();
            else
            {
                string encontrado = _tokenActual != null
                    ? $"'{_tokenActual.Lexema}' (línea {_tokenActual.Linea})"
                    : "fin de archivo";
                Errores.Add($"Error sintáctico: {mensajeError}. Se encontró {encontrado}.");
            }
        }

        // ── Validar por lexema exacto ────────────────────────────────────
        private void MatchLexema(string lexemaEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Lexema == lexemaEsperado)
                Avanzar();
            else
            {
                string encontrado = _tokenActual != null
                    ? $"'{_tokenActual.Lexema}' (línea {_tokenActual.Linea})"
                    : "fin de archivo";
                Errores.Add($"Error sintáctico: {mensajeError}. Se encontró {encontrado}.");
            }
        }

        // ── Verificar lexema sin consumir ────────────────────────────────
        private bool CheckLexema(string lexemaEsperado)
        {
            return _tokenActual != null && _tokenActual.Lexema == lexemaEsperado;
        }

        private bool CheckTipo(int tipo)
        {
            return _tokenActual != null && _tokenActual.Codigo == tipo;
        }

        // ════════════════════════════════════════════════════════════════
        //  PRODUCCIONES DE LA GRAMÁTICA
        // ════════════════════════════════════════════════════════════════

        // Programa → { Declaracion | Sentencia }
        private void ParsePrograma()
        {
            while (_tokenActual != null)
            {
                if (CheckTipo(TKN_VAR))
                    ParseDeclaracion();
                else if (CheckTipo(TKN_IF))
                    ParseIf();
                else if (CheckTipo(TKN_WHILE))
                    ParseWhile();
                else if (CheckTipo(TKN_PRINT))
                    ParsePrint();
                else if (CheckTipo(TKN_ID))
                    ParseAsignacion();
                else if (CheckTipo(TKN_LLAVE_IZQ) || CheckTipo(TKN_LLAVE_DER))
                    Avanzar(); // llaves de bloques
                else
                {
                    Errores.Add($"Error sintáctico: token inesperado '{_tokenActual.Lexema}' en línea {_tokenActual.Linea}.");
                    Avanzar(); // recuperación de error
                }
            }
        }

        // Declaracion → var ID { , ID } : Tipo ;
        private void ParseDeclaracion()
        {
            MatchTipo(TKN_VAR, "Se esperaba 'var'");
            MatchTipo(TKN_ID, "Se esperaba un identificador");

            while (CheckTipo(TKN_COMA))
            {
                Avanzar(); // consumir ','
                MatchTipo(TKN_ID, "Se esperaba un identificador después de ','");
            }

            MatchTipo(TKN_DOS_PUNTOS, "Se esperaba ':'");
            ParseTipo();
            MatchTipo(TKN_PUNTOYCOMA, "Se esperaba ';'");
        }

        // Tipo → int | float
        private void ParseTipo()
        {
            if (CheckTipo(TKN_INT) || CheckTipo(TKN_FLOAT))
                Avanzar();
            else
                Errores.Add($"Error sintáctico: se esperaba un tipo (int/float), se encontró '{_tokenActual?.Lexema}' en línea {_tokenActual?.Linea}.");
        }

        // Asignacion → ID = Expresion ;
        private void ParseAsignacion()
        {
            MatchTipo(TKN_ID, "Se esperaba un identificador");
            MatchTipo(TKN_ASIGNACION, "Se esperaba '='");
            ParseExpresion();
            MatchTipo(TKN_PUNTOYCOMA, "Se esperaba ';'");
        }

        // Expresion → Termino { ( + | - ) Termino }
        private void ParseExpresion()
        {
            ParseTermino();
            while (CheckTipo(TKN_SUMA) || CheckTipo(TKN_RESTA))
            {
                Avanzar();
                ParseTermino();
            }
        }

        // Termino → Factor { ( * | / ) Factor }
        private void ParseTermino()
        {
            ParseFactor();
            while (CheckTipo(TKN_MULT) || CheckTipo(TKN_DIV))
            {
                Avanzar();
                ParseFactor();
            }
        }

        // Factor → ID | NUM_INT | NUM_REAL | ( Expresion )
        private void ParseFactor()
        {
            if (CheckTipo(TKN_ID) || CheckTipo(TKN_ENTERO) || CheckTipo(TKN_REAL))
                Avanzar();
            else if (CheckTipo(TKN_PAREN_IZQ))
            {
                Avanzar();
                ParseExpresion();
                MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            }
            else
                Errores.Add($"Error sintáctico: se esperaba un factor, se encontró '{_tokenActual?.Lexema}' en línea {_tokenActual?.Linea}.");
        }

        // Print → print ( ID | 'texto' ) ;
        private void ParsePrint()
        {
            MatchTipo(TKN_PRINT, "Se esperaba 'print'");
            MatchTipo(TKN_PAREN_IZQ, "Se esperaba '('");

            if (CheckTipo(TKN_COMILLA))
            {
                Avanzar(); // '
                if (CheckTipo(TKN_ID)) Avanzar(); // texto
                MatchTipo(TKN_COMILLA, "Se esperaba comilla de cierre");
            }
            else if (CheckTipo(TKN_ID))
                Avanzar();
            else
                Errores.Add($"Error sintáctico: argumento de print inválido en línea {_tokenActual?.Linea}.");

            MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            MatchTipo(TKN_PUNTOYCOMA, "Se esperaba ';'");
        }

        // If → if ( Condicion ) { Programa } [ else { Programa } ]
        private void ParseIf()
        {
            MatchTipo(TKN_IF, "Se esperaba 'if'");
            MatchTipo(TKN_PAREN_IZQ, "Se esperaba '('");
            ParseCondicion();
            MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            MatchTipo(TKN_LLAVE_IZQ, "Se esperaba '{'");
            ParsePrograma_Bloque();
            MatchTipo(TKN_LLAVE_DER, "Se esperaba '}'");

            if (CheckTipo(TKN_ELSE))
            {
                Avanzar();
                MatchTipo(TKN_LLAVE_IZQ, "Se esperaba '{'");
                ParsePrograma_Bloque();
                MatchTipo(TKN_LLAVE_DER, "Se esperaba '}'");
            }
        }

        // While → while ( Condicion ) { Programa }
        private void ParseWhile()
        {
            MatchTipo(TKN_WHILE, "Se esperaba 'while'");
            MatchTipo(TKN_PAREN_IZQ, "Se esperaba '('");
            ParseCondicion();
            MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            MatchTipo(TKN_LLAVE_IZQ, "Se esperaba '{'");
            ParsePrograma_Bloque();
            MatchTipo(TKN_LLAVE_DER, "Se esperaba '}'");
        }

        // Condicion → Expresion OperadorRel Expresion
        private void ParseCondicion()
        {
            ParseExpresion();
            ParseOperadorRelacional();
            ParseExpresion();
        }

        // OperadorRel → == | > | >= | < | <=
        private void ParseOperadorRelacional()
        {
            if (CheckTipo(TKN_IGUAL_IGUAL) || CheckTipo(TKN_MAYOR) ||
                CheckTipo(TKN_MAYOR_IGUAL) || CheckTipo(TKN_MENOR) ||
                CheckTipo(TKN_MENOR_IGUAL))
                Avanzar();
            else
                Errores.Add($"Error sintáctico: se esperaba un operador relacional en línea {_tokenActual?.Linea}.");
        }

        // Bloque interior (sin consumir llaves externas)
        private void ParsePrograma_Bloque()
        {
            while (_tokenActual != null && !CheckTipo(TKN_LLAVE_DER))
            {
                if (CheckTipo(TKN_VAR)) ParseDeclaracion();
                else if (CheckTipo(TKN_IF)) ParseIf();
                else if (CheckTipo(TKN_WHILE)) ParseWhile();
                else if (CheckTipo(TKN_PRINT)) ParsePrint();
                else if (CheckTipo(TKN_ID)) ParseAsignacion();
                else
                {
                    Errores.Add($"Error sintáctico: token inesperado '{_tokenActual.Lexema}' en línea {_tokenActual.Linea}.");
                    Avanzar();
                }
            }
        }
    }
}