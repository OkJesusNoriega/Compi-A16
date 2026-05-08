using System;
using System.Collections.Generic;

namespace Compilador
{
    internal class AnalizadorLexico
    {
        private MatrizTransicion matriz = new MatrizTransicion();

        public List<Token> ProcesarLinea(string linea, int numLinea)
        {
            List<Token> tokens = new List<Token>();
            int i = 0;

            while (i < linea.Length)
            {
                char c = linea[i];

                // Ignorar espacios
                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                // Comentarios //
                if (c == '/' && i + 1 < linea.Length && linea[i + 1] == '/')
                {
                    break; // ignorar el resto de la línea
                }

                // STRINGS 'texto'
                if (c == '\'')
                {
                    string str = "";
                    i++;
                    while (i < linea.Length && linea[i] != '\'')
                    {
                        str += linea[i];
                        i++;
                    }

                    tokens.Add(new Token(400, str, numLinea)); // string literal
                    i++;
                    continue;
                }

                // Autómata con matriz de transición
                int estado = MatrizTransicion.ESTADO_INICIAL;
                string lexema = "";

                while (i < linea.Length && estado != -1)
                {
                    char actual = linea[i];
                    int siguiente = matriz.ObtenerSiguienteEstado(estado, actual);

                    if (siguiente == -1)
                        break;

                    lexema += actual;
                    estado = siguiente;
                    i++;
                }

                // Obtener token según estado final
                int tipoToken = matriz.ObtenerToken(estado, lexema);

                if (tipoToken != -1)
                {
                    tokens.Add(new Token(tipoToken, lexema, numLinea));
                }
                else
                {
                    // Operadores y símbolos
                    switch (c)
                    {
                        case ':':
                            if (i + 1 < linea.Length && linea[i + 1] == '=')
                            {
                                tokens.Add(new Token(304, ":=", numLinea)); // asignación
                                i += 2;
                                continue;
                            }
                            else
                            {
                                tokens.Add(new Token(312, ":", numLinea));
                                i++;
                                continue;
                            }

                        case '=': tokens.Add(new Token(305, "=", numLinea)); break;
                        case ';': tokens.Add(new Token(311, ";", numLinea)); break;
                        case '(': tokens.Add(new Token(313, "(", numLinea)); break;
                        case ')': tokens.Add(new Token(314, ")", numLinea)); break;
                        case '{': tokens.Add(new Token(315, "{", numLinea)); break;
                        case '}': tokens.Add(new Token(316, "}", numLinea)); break;
                        case '+': tokens.Add(new Token(317, "+", numLinea)); break;
                        case ',': tokens.Add(new Token(318, ",", numLinea)); break;
                        default: tokens.Add(new Token(310, c.ToString(), numLinea)); break;
                    }
                    i++;
                }
            }

            return tokens;
        }
    }
}
