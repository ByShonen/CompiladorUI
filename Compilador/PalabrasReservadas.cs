namespace Compilador
{
    public class PalabrasReservadas
    {
        private static readonly Dictionary<string, (string nombre, int codigo)> _reservadas =
            new()
            {
                { "var",   ("VAR",   101) },
                { "int",   ("INT",   102) },
                { "float", ("FLOAT", 103) },
                { "print", ("PRINT", 104) },
                { "if",    ("IF",    105) },
                { "else",  ("ELSE",  106) },
                { "while", ("WHILE", 107) },
            };

        public static string ObtenerTipo(string lexema) =>
            _reservadas.TryGetValue(lexema, out var t) ? t.nombre : "ID";

        public static int ObtenerCodigo(string lexema) =>
            _reservadas.TryGetValue(lexema, out var t) ? t.codigo : 100;
    }
}