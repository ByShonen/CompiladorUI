using System;
using System.Collections.Generic;
using System.Linq;

namespace Compilador
{
    public class AnalizadorSintactico
    {
        // ── Campos ───────────────────────────────────────────────────────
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

        // Palabras reservadas Pascal adicionales (usamos el tipo string)
        private const string TKN_PROGRAM = "PROGRAM";
        private const string TKN_BEGIN = "BEGIN";
        private const string TKN_END = "END";
        private const string TKN_PROCEDURE = "PROCEDURE";

        // ── Parse — punto de entrada ─────────────────────────────────────
        public void Parse(List<Token> tokensTotales)
        {
            _tokens = tokensTotales
                .Where(t => t.Tipo != "COMENTARIO")
                .ToList();

            Errores.Clear();
            _posicionActual = 0;

            if (_tokens.Count == 0)
            {
                Errores.Add("El código fuente está vacío o no generó tokens válidos.");
                return;
            }

            _tokenActual = _tokens[_posicionActual];

            try
            {
                ParserPrograma();

                if (_posicionActual < _tokens.Count && _tokenActual.Tipo != "-1")
                {
                    Errores.Add($"Error en línea {_tokenActual.Linea}: " +
                                $"Tokens inesperados después del fin del programa " +
                                $"('{_tokenActual.Lexema}').");
                }
            }
            catch (Exception ex)
            {
                Errores.Add(ex.Message);
            }
        }

        // ── ParserPrograma ───────────────────────────────────────────────
        // Si el código empieza con PROGRAM sigue estructura Pascal formal,
        // si no, analiza directamente como bloque de sentencias libre.
        private void ParserPrograma()
        {
            if (_tokenActual != null && _tokenActual.Tipo == TKN_PROGRAM)
            {
                MatchTipo_Str(TKN_PROGRAM, "Se esperaba 'PROGRAM'");
                MatchTipo(TKN_ID, "Se esperaba identificador del programa");
                MatchLexema(";", "Falta ';' después del identificador del programa");
                ParserBloque();
                MatchLexema(".", "Falta '.' al finalizar el programa");
            }
            else
            {
                // Modo libre: sentencias sin encabezado Pascal
                ParserInstrucciones();
            }
        }

        // ── ParserBloque ─────────────────────────────────────────────────
        // VAR? → PROCEDURE* → BEGIN instrucciones END
        private void ParserBloque()
        {
            // Opcional: sección de variables
            if (_tokenActual != null && _tokenActual.Codigo == TKN_VAR)
                ParserDeclaracionesVariables();

            // Opcional: procedimientos
            while (_tokenActual != null && _tokenActual.Tipo == TKN_PROCEDURE)
                ParserDeclaracionProcedimiento();

            MatchTipo_Str(TKN_BEGIN, "Se esperaba 'BEGIN'");
            ParserInstrucciones();
            MatchTipo_Str(TKN_END, "Se esperaba 'END'");
        }

        // ── ParserDeclaracionesVariables ─────────────────────────────────
        // VAR ID { , ID } : Tipo ; { ID { , ID } : Tipo ; }
        private void ParserDeclaracionesVariables()
        {
            MatchTipo(TKN_VAR, "Se esperaba 'VAR'");

            while (_tokenActual != null && _tokenActual.Codigo == TKN_ID)
            {
                MatchTipo(TKN_ID, "Se esperaba identificador de variable");

                while (CheckLexema(","))
                {
                    Avanzar(); // consumir ','
                    MatchTipo(TKN_ID, "Se esperaba identificador después de la ','");
                }

                MatchLexema(":", "Falta ':' en la declaración de variable");
                ParserTipo();
                MatchLexema(";", "Falta ';' al final de la declaración de variable");
            }
        }

        // ── ParserTipo ───────────────────────────────────────────────────
        private void ParserTipo()
        {
            if (_tokenActual != null &&
               (_tokenActual.Codigo == TKN_INT || _tokenActual.Codigo == TKN_FLOAT))
                Avanzar();
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"se esperaba tipo (int/float), " +
                                    $"se encontró '{_tokenActual?.Lexema}'.");
        }

        // ── ParserDeclaracionProcedimiento ───────────────────────────────
        // PROCEDURE ID ; Bloque ;
        private void ParserDeclaracionProcedimiento()
        {
            MatchTipo_Str(TKN_PROCEDURE, "Se esperaba 'PROCEDURE'");
            MatchTipo(TKN_ID, "Se esperaba nombre del procedimiento");
            MatchLexema(";", "Falta ';' después del nombre del procedimiento");
            ParserBloque();
            MatchLexema(";", "Falta ';' al finalizar el procedimiento");
        }

        // ── ParserInstrucciones ──────────────────────────────────────────
        // Lista de instrucciones separadas por ';'
        private void ParserInstrucciones()
        {
            ParserInstruccion();

            while (_tokenActual != null && CheckLexema(";"))
            {
                Avanzar(); // consumir ';'

                // Si viene END o fin de tokens, salir
                if (_tokenActual == null ||
                    _tokenActual.Tipo == TKN_END ||
                    _tokenActual.Tipo == "-1")
                    break;

                ParserInstruccion();
            }
        }

        // ── ParserInstruccion ────────────────────────────────────────────
        private void ParserInstruccion()
        {
            if (_tokenActual == null || _tokenActual.Tipo == "-1") return;

            if (_tokenActual.Codigo == TKN_ID)
                ParserAsignacion();
            else if (_tokenActual.Codigo == TKN_IF)
                ParserIf();
            else if (_tokenActual.Codigo == TKN_WHILE)
                ParserWhile();
            else if (_tokenActual.Codigo == TKN_PRINT)
                ParserPrint();
            else if (_tokenActual.Codigo == TKN_VAR)
                ParserDeclaracionesVariables();
            // instrucción vacía (permitida en Pascal antes de END)
        }

        // ── ParserAsignacion ─────────────────────────────────────────────
        private void ParserAsignacion()
        {
            MatchTipo(TKN_ID, "Se esperaba un identificador");
            MatchTipo(TKN_ASIGNACION, "Se esperaba '='");
            ParserExpresion();
        }

        // ── ParserExpresion ──────────────────────────────────────────────
        private void ParserExpresion()
        {
            ParserTermino();
            while (_tokenActual != null &&
                  (_tokenActual.Codigo == TKN_SUMA || _tokenActual.Codigo == TKN_RESTA))
            {
                Avanzar();
                ParserTermino();
            }
        }

        // ── ParserTermino ────────────────────────────────────────────────
        private void ParserTermino()
        {
            ParserFactor();
            while (_tokenActual != null &&
                  (_tokenActual.Codigo == TKN_MULT || _tokenActual.Codigo == TKN_DIV))
            {
                Avanzar();
                ParserFactor();
            }
        }

        // ── ParserFactor ─────────────────────────────────────────────────
        private void ParserFactor()
        {
            if (_tokenActual == null) return;

            if (_tokenActual.Codigo == TKN_ID ||
                _tokenActual.Codigo == TKN_ENTERO ||
                _tokenActual.Codigo == TKN_REAL)
            {
                Avanzar();
            }
            else if (_tokenActual.Codigo == TKN_PAREN_IZQ)
            {
                Avanzar();
                ParserExpresion();
                MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            }
            else
            {
                throw new Exception($"Error sintáctico en línea {_tokenActual.Linea}: " +
                                    $"se esperaba un factor, " +
                                    $"se encontró '{_tokenActual.Lexema}'.");
            }
        }

        // ── ParserIf ─────────────────────────────────────────────────────
        private void ParserIf()
        {
            MatchTipo(TKN_IF, "Se esperaba 'if'");
            MatchTipo(TKN_PAREN_IZQ, "Se esperaba '('");
            ParserCondicion();
            MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            MatchTipo(TKN_LLAVE_IZQ, "Se esperaba '{'");
            ParserBloqueLibre();
            MatchTipo(TKN_LLAVE_DER, "Se esperaba '}'");

            if (_tokenActual?.Codigo == TKN_ELSE)
            {
                Avanzar();
                MatchTipo(TKN_LLAVE_IZQ, "Se esperaba '{'");
                ParserBloqueLibre();
                MatchTipo(TKN_LLAVE_DER, "Se esperaba '}'");
            }
        }

        // ── ParserWhile ──────────────────────────────────────────────────
        private void ParserWhile()
        {
            MatchTipo(TKN_WHILE, "Se esperaba 'while'");
            MatchTipo(TKN_PAREN_IZQ, "Se esperaba '('");
            ParserCondicion();
            MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            MatchTipo(TKN_LLAVE_IZQ, "Se esperaba '{'");
            ParserBloqueLibre();
            MatchTipo(TKN_LLAVE_DER, "Se esperaba '}'");
        }

        // ── ParserPrint ──────────────────────────────────────────────────
        private void ParserPrint()
        {
            MatchTipo(TKN_PRINT, "Se esperaba 'print'");
            MatchTipo(TKN_PAREN_IZQ, "Se esperaba '('");

            if (_tokenActual?.Codigo == TKN_COMILLA)
            {
                Avanzar();
                if (_tokenActual?.Codigo == TKN_ID) Avanzar();
                MatchTipo(TKN_COMILLA, "Se esperaba comilla de cierre");
            }
            else if (_tokenActual?.Codigo == TKN_ID)
                Avanzar();
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"argumento de print inválido.");

            MatchTipo(TKN_PAREN_DER, "Se esperaba ')'");
            MatchTipo(TKN_PUNTOYCOMA, "Se esperaba ';'");
        }

        // ── ParserCondicion ──────────────────────────────────────────────
        private void ParserCondicion()
        {
            ParserExpresion();
            ParserOperadorRelacional();
            ParserExpresion();
        }

        // ── ParserOperadorRelacional ─────────────────────────────────────
        private void ParserOperadorRelacional()
        {
            if (_tokenActual != null &&
               (_tokenActual.Codigo == TKN_IGUAL_IGUAL ||
                _tokenActual.Codigo == TKN_MAYOR ||
                _tokenActual.Codigo == TKN_MAYOR_IGUAL ||
                _tokenActual.Codigo == TKN_MENOR ||
                _tokenActual.Codigo == TKN_MENOR_IGUAL))
                Avanzar();
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"se esperaba un operador relacional.");
        }

        // ── ParserBloqueLibre (para if/while con llaves) ─────────────────
        private void ParserBloqueLibre()
        {
            while (_tokenActual != null && _tokenActual.Codigo != TKN_LLAVE_DER
                   && _tokenActual.Tipo != "-1")
            {
                if (_tokenActual.Codigo == TKN_VAR) ParserDeclaracionesVariables();
                else if (_tokenActual.Codigo == TKN_IF) ParserIf();
                else if (_tokenActual.Codigo == TKN_WHILE) ParserWhile();
                else if (_tokenActual.Codigo == TKN_PRINT) ParserPrint();
                else if (_tokenActual.Codigo == TKN_ID)
                {
                    ParserAsignacion();
                    if (_tokenActual?.Codigo == TKN_PUNTOYCOMA) Avanzar();
                }
                else
                {
                    Errores.Add($"Error sintáctico en línea {_tokenActual.Linea}: " +
                                $"token inesperado '{_tokenActual.Lexema}'.");
                    Avanzar();
                }
            }
        }

        // ── MatchTipo (por código numérico) ──────────────────────────────
        private void MatchTipo(int tipoEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Codigo == tipoEsperado)
                Avanzar();
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"{mensajeError}. Encontrado '{_tokenActual?.Lexema}'.");
        }

        // ── MatchTipo_Str (por nombre de tipo string) ─────────────────────
        private void MatchTipo_Str(string tipoEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Tipo == tipoEsperado)
                Avanzar();
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"{mensajeError}. Encontrado '{_tokenActual?.Lexema}'.");
        }

        // ── MatchLexema ──────────────────────────────────────────────────
        private void MatchLexema(string lexemaEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Lexema == lexemaEsperado)
                Avanzar();
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"{mensajeError}. Encontrado '{_tokenActual?.Lexema}'.");
        }

        // ── CheckLexema ──────────────────────────────────────────────────
        private bool CheckLexema(string lexemaEsperado)
        {
            return _tokenActual != null && _tokenActual.Lexema == lexemaEsperado;
        }

        // ── Avanzar ──────────────────────────────────────────────────────
        private void Avanzar()
        {
            _posicionActual++;
            if (_posicionActual < _tokens.Count)
                _tokenActual = _tokens[_posicionActual];
            else
                _tokenActual = new Token("-1", "EOF", _tokenActual?.Linea ?? 0, -1);
        }
    }
}