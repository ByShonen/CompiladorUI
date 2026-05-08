namespace Compilador
{
    public class EntradaSimbolo
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public int LineaDeclaracion { get; set; }

        public EntradaSimbolo(string nombre, string tipo, int linea)
        {
            Nombre = nombre;
            Tipo = tipo;
            LineaDeclaracion = linea;
        }

        public override string ToString() => $"[{Tipo}] {Nombre} (Línea {LineaDeclaracion})";
    }
}