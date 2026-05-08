namespace Compilador
{
    public class PalabrasReservadas
    {
        private static readonly Dictionary<string, (string nombre, int codigo)> _reservadas =
            new()
            {
                { "var",       ("VAR",       101) },
                { "int",       ("INT",       102) },
                { "float",     ("FLOAT",     103) },
                { "print",     ("PRINT",     104) },
                { "if",        ("IF",        105) },
                { "else",      ("ELSE",      106) },
                { "while",     ("WHILE",     107) },
                // Pascal
                { "PROGRAM",   ("PROGRAM",   108) },
                { "BEGIN",     ("BEGIN",     109) },
                { "END",       ("END",       110) },
                { "PROCEDURE", ("PROCEDURE", 111) },
                { "THEN",      ("THEN",      112) },
                { "DO",        ("DO",        113) },
                { "WRITE",     ("WRITE",     114) },
                { "WRITELN",   ("WRITELN",   115) },
                { "VAR",       ("VAR",       101) },
                { "INT",       ("INT",       102) },
                { "FLOAT",     ("FLOAT",     103) },
                { "IF",        ("IF",        105) },
                { "ELSE",      ("ELSE",      106) },
                { "WHILE",     ("WHILE",     107) },
            };

        public static string ObtenerTipo(string lexema) =>
            _reservadas.TryGetValue(lexema, out var t) ? t.nombre : "ID";

        public static int ObtenerCodigo(string lexema) =>
            _reservadas.TryGetValue(lexema, out var t) ? t.codigo : 100;
    }
}