namespace Compilador
{
    public class TablaSimbolos
    {
        private Dictionary<string, EntradaSimbolo> _simbolos = new();
        private List<string> _errores = new();

        public List<string> Errores => _errores;

        public void Declarar(string nombre, string tipo, int linea)
        {
            if (_simbolos.ContainsKey(nombre))
            {
                _errores.Add($"Error semántico: La variable '{nombre}' ya fue declarada en línea {_simbolos[nombre].LineaDeclaracion}");
                return;
            }
            _simbolos[nombre] = new EntradaSimbolo(nombre, tipo, linea);
        }

        public EntradaSimbolo? Buscar(string nombre)
        {
            return _simbolos.TryGetValue(nombre, out var entrada) ? entrada : null;
        }

        public bool EstaDeclarada(string nombre) => _simbolos.ContainsKey(nombre);

        public string? ObtenerTipo(string nombre) => Buscar(nombre)?.Tipo;

        public void Limpiar() { _simbolos.Clear(); _errores.Clear(); }

        public List<EntradaSimbolo> ObtenerTodos() => _simbolos.Values.ToList();

        public List<string> GenerarReporte()
        {
            var reporte = new List<string>();
            foreach (var simbolo in _simbolos.Values.OrderBy(s => s.Nombre))
            {
                reporte.Add($"  {simbolo.Nombre,-15} {simbolo.Tipo,-8} Línea {simbolo.LineaDeclaracion}");
            }
            return reporte;
        }
    }
}