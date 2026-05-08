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
        private TablaSimbolos _tablaSimbolos = new();

        public TablaSimbolos TablaSimbolos => _tablaSimbolos;

        // ── Constantes de tokens ─────────────────────────────────────────
        private const int TKN_ID = 100;
        private const int TKN_VAR = 101;
        private const int TKN_INT = 102;
        private const int TKN_FLOAT = 103;
        private const int TKN_PRINT = 104;
        private const int TKN_IF = 105;
        private const int TKN_ELSE = 106;
        private const int TKN_WHILE = 107;
        private const int TKN_PROGRAM = 108;
        private const int TKN_BEGIN = 109;
        private const int TKN_END = 110;
        private const int TKN_PROCEDURE = 111;
        private const int TKN_THEN = 112;
        private const int TKN_DO = 113;
        private const int TKN_WRITE = 114;
        private const int TKN_WRITELN = 115;
        private const int TKN_ENTERO = 200;
        private const int TKN_REAL = 201;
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
        private const int TKN_ASIG_PASCAL = 320; // :=

        // ── Parse ────────────────────────────────────────────────────────
        public void Parse(List<Token> tokensTotales)
        {
            _tokens = tokensTotales
                .Where(t => t.Tipo != "COMENTARIO")
                .ToList();

            Errores.Clear();
            _tablaSimbolos.Limpiar();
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
                    Errores.Add($"Error en línea {_tokenActual.Linea}: " +
                                $"Tokens inesperados después del fin del programa " +
                                $"('{_tokenActual.Lexema}').");
            }
            catch (Exception ex)
            {
                Errores.Add(ex.Message);
            }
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

        // ── MatchTipo ────────────────────────────────────────────────────
        private void MatchTipo(int tipoEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Codigo == tipoEsperado)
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
        private bool CheckLexema(string lexemaEsperado) =>
            _tokenActual != null && _tokenActual.Lexema == lexemaEsperado;

        // ── CheckTipo ────────────────────────────────────────────────────
        private bool CheckTipo(int tipo) =>
            _tokenActual != null && _tokenActual.Codigo == tipo;

        // ════════════════════════════════════════════════════════════════
        //  PRODUCCIONES
        // ════════════════════════════════════════════════════════════════

        // Programa → PROGRAM ID ; Bloque .
        //          | Instrucciones (modo libre)
        private void ParserPrograma()
        {
            if (CheckTipo(TKN_PROGRAM))
            {
                MatchTipo(TKN_PROGRAM, "Se esperaba 'PROGRAM'");
                MatchTipo(TKN_ID, "Se esperaba identificador del programa");
                MatchLexema(";", "Falta ';' después del identificador del programa");
                ParserBloque();
                MatchLexema(".", "Falta '.' al finalizar el programa");
            }
            else
            {
                ParserInstrucciones();
            }
        }

        // Bloque → [VAR DeclaracionesVariables] [PROCEDURE*] BEGIN Instrucciones END
        private void ParserBloque()
        {
            // Opcional: sección de variables
            if (CheckTipo(TKN_VAR))
                ParserDeclaracionesVariables();

            // Opcional: procedimientos
            while (CheckTipo(TKN_PROCEDURE))
                ParserDeclaracionProcedimiento();

            MatchTipo(TKN_BEGIN, "Se esperaba 'BEGIN'");
            ParserInstrucciones();
            MatchTipo(TKN_END, "Se esperaba 'END'");
        }

        // DeclaracionesVariables → VAR ID {, ID} : Tipo ; { ID {, ID} : Tipo ; }
        private void ParserDeclaracionesVariables()
        {
            MatchTipo(TKN_VAR, "Se esperaba 'VAR'");

            while (CheckTipo(TKN_ID))
            {
                List<string> listaIds = new();
                listaIds.Add(_tokenActual.Lexema);
                MatchTipo(TKN_ID, "Se esperaba identificador de variable");

                while (CheckLexema(","))
                {
                    Avanzar();
                    listaIds.Add(_tokenActual.Lexema);
                    MatchTipo(TKN_ID, "Se esperaba identificador después de la ','");
                }

                MatchLexema(":", "Falta ':' en la declaración de variable");
                string tipo = _tokenActual.Lexema;
                ParserTipo();
                MatchLexema(";", "Falta ';' al final de la declaración de variable");

                foreach (var id in listaIds)
                    _tablaSimbolos.Declarar(id, tipo, _tokenActual.Linea);
            }
        }

        // Tipo → INT | FLOAT
        private void ParserTipo()
        {
            if (CheckTipo(TKN_INT))
                Avanzar(); // consumir INT
            else if (CheckTipo(TKN_FLOAT))
                Avanzar(); // consumir FLOAT
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"Se esperaba un tipo de dato válido (INT o FLOAT).");
        }

        // DeclaracionProcedimiento → PROCEDURE ID [(ID : Tipo)] ; Bloque ;
        private void ParserDeclaracionProcedimiento()
        {
            MatchTipo(TKN_PROCEDURE, "Se esperaba 'PROCEDURE'");
            MatchTipo(TKN_ID, "Se esperaba nombre del procedimiento");

            if (CheckLexema("("))
            {
                Avanzar(); // consumir '('
                if (CheckTipo(TKN_ID))
                {
                    MatchTipo(TKN_ID, "Identificador de parámetro");
                    MatchLexema(":", "Falta ':'");
                    ParserTipo();
                }
                MatchLexema(")", "Falta ')'");
            }

            MatchLexema(";", "Falta ';' después de cabecera de procedimiento");
            ParserBloque();
            MatchLexema(";", "Falta ';' después de cuerpo de procedimiento");
        }

        // Instrucciones → Instruccion { ; Instruccion }
        private void ParserInstrucciones()
        {
            ParserInstruccion();
            while (CheckLexema(";"))
            {
                Avanzar(); // consumir ';'
                if (CheckTipo(TKN_END) || _tokenActual.Tipo == "-1")
                    break;
                ParserInstruccion();
            }
        }

        // Instruccion → Asignacion | IF | WHILE | BEGIN..END | WRITE | WRITELN | PRINT | ε
        private void ParserInstruccion()
        {
            if (_tokenActual == null || _tokenActual.Tipo == "-1") return;

            // Asignación: ID := Expresion
            if (CheckTipo(TKN_ID))
            {
                string nombreVar = _tokenActual.Lexema;
                var entrada = _tablaSimbolos.Buscar(nombreVar);
                if (entrada == null)
                    Errores.Add($"Error semántico en línea {_tokenActual.Linea}: La variable '{nombreVar}' no ha sido declarada.");

                Avanzar(); 
                MatchLexema(":=", "Se esperaba operador de asignación ':='");
                string tipoExpr = ObtenerTipoExpresion();

                if (entrada != null)
                    ValidarAsignacion(entrada.Tipo, tipoExpr);
            }
            // Condicional IF
            else if (CheckTipo(TKN_IF))
            {
                Avanzar(); // consumir IF
                ParserExpresion();
                MatchTipo(TKN_THEN, "Se esperaba 'THEN'");
                ParserInstruccion();

                if (CheckTipo(TKN_ELSE))
                {
                    Avanzar(); // consumir ELSE
                    ParserInstruccion();
                }
            }
            // Bucle WHILE
            else if (CheckTipo(TKN_WHILE))
            {
                Avanzar(); // consumir WHILE
                ParserExpresion();
                MatchTipo(TKN_DO, "Se esperaba 'DO'");
                ParserInstruccion();
            }
            // Bloque anidado BEGIN ... END
            else if (CheckTipo(TKN_BEGIN))
            {
                Avanzar(); // consumir BEGIN
                ParserInstrucciones();
                MatchTipo(TKN_END, "Se esperaba 'END' en bloque anidado");
            }
            // Imprimir: WRITE / WRITELN / PRINT
            else if (CheckTipo(TKN_WRITE) || CheckTipo(TKN_WRITELN) || CheckTipo(TKN_PRINT))
            {
                Avanzar(); // consumir palabra de salida
                MatchLexema("(", "Falta '(' para función de impresión");
                ParserExpresion();
                while (CheckLexema(","))
                {
                    Avanzar();
                    ParserExpresion();
                }
                MatchLexema(")", "Falta ')' en la función de impresión");
            }
            // instrucción vacía (permitido antes de END)
        }

        // Expresion → Termino { (+|-|==|>|>=|<|<=|<>) Termino }
        private void ParserExpresion()
        {
            ParserTermino();
            while (CheckLexema("+") || CheckLexema("-") || CheckLexema("==") ||
                   CheckLexema(">") || CheckLexema("<") || CheckLexema(">=") ||
                   CheckLexema("<=") || CheckLexema("<>"))
            {
                Avanzar(); // consumir operador
                ParserTermino();
            }
        }

        // Termino → Factor { (* | /) Factor }
        private void ParserTermino()
        {
            ParserFactor();
            while (CheckLexema("*") || CheckLexema("/"))
            {
                Avanzar(); // consumir operador
                ParserFactor();
            }
        }

        // Factor → ID | NUM_ENTERO | NUM_REAL | ( Expresion )
        private void ParserFactor()
        {
            if (CheckTipo(TKN_ID))
            {
                if (!_tablaSimbolos.EstaDeclarada(_tokenActual.Lexema))
                    Errores.Add($"Error semántico en línea {_tokenActual.Linea}: La variable '{_tokenActual.Lexema}' no ha sido declarada.");
                Avanzar();
            }
            else if (CheckTipo(TKN_ENTERO) || CheckTipo(TKN_REAL))
                Avanzar(); // Número
            else if (CheckLexema("("))
            {
                Avanzar(); // Paréntesis abre
                ParserExpresion();
                MatchLexema(")", "Se esperaba ')' tras expresión");
            }
            else
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: " +
                                    $"Se esperaba un FACTOR (Identificador, Número o '('), " +
                                    $"pero se encontró '{_tokenActual?.Lexema}'.");
        }

        private string ObtenerTipoExpresion()
        {
            return ObtenerTipoTermino();
        }

        private string ObtenerTipoTermino()
        {
            string tipoActual = ObtenerTipoFactor();

            while (CheckLexema("*") || CheckLexema("/"))
            {
                Avanzar();
                string tipoOtro = ObtenerTipoFactor();
                tipoActual = PromocionarTipos(tipoActual, tipoOtro);
            }

            return tipoActual;
        }

        private string ObtenerTipoFactor()
        {
            if (CheckTipo(TKN_ID))
            {
                var entrada = _tablaSimbolos.Buscar(_tokenActual.Lexema);
                string tipo = entrada?.Tipo ?? "INT";
                Avanzar();
                return tipo;
            }
            if (CheckTipo(TKN_ENTERO)) { Avanzar(); return "INT"; }
            if (CheckTipo(TKN_REAL)) { Avanzar(); return "FLOAT"; }
            if (CheckLexema("("))
            {
                Avanzar();
                string tipo = ObtenerTipoExpresion();
                MatchLexema(")", "Falta ')'");
                return tipo;
            }
            return "INT";
        }

        private string PromocionarTipos(string t1, string t2)
        {
            if (t1 == "FLOAT" || t2 == "FLOAT") return "FLOAT";
            return "INT";
        }

        private void ValidarAsignacion(string tipoVariable, string tipoExpresion)
        {
            if (tipoVariable != tipoExpresion)
            {
                Errores.Add($"Error semántico: No se puede asignar valor '{tipoExpresion}' a variable de tipo '{tipoVariable}'.");
            }
        }
    }
}