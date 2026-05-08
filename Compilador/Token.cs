namespace Compilador
{
    public class Token
    {
        public int Tipo { get; set; }       // Código numérico del token (ej. 101, 102, etc.)
        public string Lexema { get; set; }  // Texto original (ej. "var", "x", "10")
        public int Linea { get; set; }      // Número de línea donde aparece

        public Token(int tipo, string lexema, int linea = 0)
        {
            Tipo = tipo;
            Lexema = lexema;
            Linea = linea;
        }

        public override string ToString()
        {
            return $"[{Tipo}] {Lexema} (Línea {Linea})";
        }
    }
}
