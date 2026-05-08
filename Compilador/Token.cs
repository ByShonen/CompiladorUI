namespace Compilador
{
    public class Token
    {
        public string Tipo { get; set; }
        public string Lexema { get; set; }
        public int Linea { get; set; }
        public int Codigo { get; set; }

        public Token(string tipo, string lexema, int linea, int codigo)
        {
            Tipo = tipo;
            Lexema = lexema;
            Linea = linea;
            Codigo = codigo;
        }

        public override string ToString() =>
            $"[{Codigo}] {Tipo} \"{Lexema}\" (Línea {Linea})";
    }
}
