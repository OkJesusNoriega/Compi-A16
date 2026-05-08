using System;

namespace Compilador
{
    internal class MatrizTransicion
    {
        // Estados
        public const int ESTADO_INICIAL = 0;
        public const int ESTADO_IDENTIFICADOR = 1;
        public const int ESTADO_NUMERO = 2;
        public const int ESTADO_REAL = 3;
        public const int ESTADO_IGUAL = 4;
        public const int ESTADO_MAYOR = 5;
        public const int ESTADO_MENOR = 6;
        public const int ESTADO_SLASH = 7;
        public const int ESTADO_COMENTARIO = 8;

        // Obtener columna según el carácter
        public int ObtenerColumna(char c)
        {
            if (char.IsLetter(c)) return 0;        // letra
            if (char.IsDigit(c)) return 1;         // número
            if (c == '.') return 2;                // punto
            if (c == '=') return 3;                // =
            if (c == '>') return 4;                // >
            if (c == '<') return 5;                // <
            if (c == '/') return 6;                // /
            if (char.IsWhiteSpace(c)) return 7;    // espacio

            return 8; // otros símbolos
        }

        // Matriz de transición
        public int[,] matriz =
        {
            // L  D  .  =  >  <  /  ws  otro
            { 1, 2,-1, 4, 5, 6, 7, 0, -1 }, // 0 inicio
            { 1, 1,-1,-1,-1,-1,-1,-1,-1 }, // 1 identificador
            { -1,2, 3,-1,-1,-1,-1,-1,-1 }, // 2 número
            { -1,3,-1,-1,-1,-1,-1,-1,-1 }, // 3 real
            { -1,-1,-1,-1,-1,-1,-1,-1,-1 }, // 4 =
            { -1,-1,-1,-1,-1,-1,-1,-1,-1 }, // 5 >
            { -1,-1,-1,-1,-1,-1,-1,-1,-1 }, // 6 <
            { -1,-1,-1,-1,-1,-1, 8,-1,-1 }, // 7 /
            { 8, 8, 8, 8, 8, 8, 8, 8, 8 }  // 8 comentario
        };

        public int ObtenerSiguienteEstado(int estado, char c)
        {
            int columna = ObtenerColumna(c);

            if (columna == -1)
                return -1;

            return matriz[estado, columna];
        }

        // Estados de aceptación (tokens)
        public int ObtenerToken(int estado, string lexema)
        {
            switch (estado)
            {
                case ESTADO_IDENTIFICADOR:
                    switch (lexema.ToLower())
                    {
                        case "program": return 106;
                        case "var": return 102;
                        case "begin": return 107;
                        case "end": return 108;
                        case "write": return 109;
                        case "writeln": return 110;
                        case "print": return 103;
                        case "if": return 104;
                        case "else": return 105;
                        case "then": return 111;
                        case "do": return 112;
                        case "int": return 101;
                        case "float": return 113;
                        default: return 100; // identificador genérico
                    }

                case ESTADO_NUMERO:
                    return 201;

                case ESTADO_REAL:
                    return 202;

                case ESTADO_IGUAL:
                    return 305;

                case ESTADO_MAYOR:
                    return 306;

                case ESTADO_MENOR:
                    return 308;

                default:
                    return -1;
            }
        }
    }
}
