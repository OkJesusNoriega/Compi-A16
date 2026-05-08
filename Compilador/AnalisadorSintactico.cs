using System;
using System.Collections.Generic;

namespace Compilador.UI
{
    internal class AnalizadorSintactico
    {
        private List<Token> _tokens = new List<Token>();
        private int _posicionActual;
        private Token? _tokenActual;

        public List<string> Errores = new List<string>();
        public List<string> ErroresSemanticos = new List<string>();

        // TABLA DE SÍMBOLOS DETALLADA: variable -> (tipo, linea)
        private Dictionary<string, (string Tipo, int Linea)> tablaSimbolosDetallada =
            new Dictionary<string, (string Tipo, int Linea)>();

        // Constantes de tokens
        private const int TKN_ID = 100;
        private const int TKN_INT = 101;
        private const int TKN_VAR = 102;
        private const int TKN_PRINT = 103;
        private const int TKN_IF = 104;
        private const int TKN_ELSE = 105;
        private const int TKN_PROGRAM = 106;
        private const int TKN_BEGIN = 107;
        private const int TKN_END = 108;
        private const int TKN_WRITE = 109;
        private const int TKN_WRITELN = 110;
        private const int TKN_THEN = 111;
        private const int TKN_DO = 112;
        private const int TKN_FLOAT = 113;

        private const int TKN_ENTERO = 201;
        private const int TKN_REAL = 202;

        private const int TKN_ASIGNACION = 304; // :=
        private const int TKN_PUNTOYCOMA = 311; // ;
        private const int TKN_COMA = 318;

        public void Parse(List<Token> tokensTotales)
        {
            _tokens = tokensTotales;
            _posicionActual = 0;

            if (_tokens.Count > 0)
                _tokenActual = _tokens[_posicionActual];

            try
            {
                Programa();
            }
            catch (Exception ex)
            {
                Errores.Add(ex.Message);
            }
        }

        public Dictionary<string, (string Tipo, int Linea)> ObtenerTablaSimbolos()
        {
            return tablaSimbolosDetallada;
        }

        private void Avanzar()
        {
            if (_posicionActual < _tokens.Count - 1)
            {
                _posicionActual++;
                _tokenActual = _tokens[_posicionActual];
            }
            else
            {
                _tokenActual = null;
            }
        }

        private void MatchTipo(int tipoEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Tipo == tipoEsperado)
            {
                Avanzar();
            }
            else
            {
                Errores.Add($"{mensajeError} (Encontrado: {_tokenActual?.Lexema})");
                Avanzar();
            }
        }

        private void MatchLexema(string lexemaEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Lexema == lexemaEsperado)
            {
                Avanzar();
            }
            else
            {
                Errores.Add($"{mensajeError} (Encontrado: {_tokenActual?.Lexema})");
                Avanzar();
            }
        }

        // ==========================================================
        // PRODUCCIONES
        // ==========================================================

        private void Programa()
        {
            MatchTipo(TKN_PROGRAM, "Se esperaba 'PROGRAM'");
            MatchTipo(TKN_ID, "Se esperaba nombre del programa");
            MatchTipo(TKN_PUNTOYCOMA, "Se esperaba ';' después del encabezado");

            ParserDeclaracionesVariables();
            ParserBloque();
            MatchLexema(".", "Se esperaba '.' al final del programa");
        }

        private void ParserDeclaracionesVariables()
        {
            if (_tokenActual != null && _tokenActual.Tipo == TKN_VAR)
            {
                Avanzar(); // consumir VAR

                while (_tokenActual != null && _tokenActual.Tipo == TKN_ID)
                {
                    List<(string Nombre, int Linea)> vars = new List<(string, int)>();

                    vars.Add((_tokenActual.Lexema, _tokenActual.Linea));
                    MatchTipo(TKN_ID, "Se esperaba identificador de variable");

                    while (_tokenActual != null && _tokenActual.Tipo == TKN_COMA)
                    {
                        Avanzar(); // consumir ,

                        vars.Add((_tokenActual.Lexema, _tokenActual.Linea));
                        MatchTipo(TKN_ID, "Se esperaba identificador después de ','");
                    }

                    MatchLexema(":", "Se esperaba ':'");

                    string tipo = _tokenActual != null ? _tokenActual.Lexema.ToUpper() : "";

                    ParserTipo();

                    if (tipo != "INT" && tipo != "FLOAT")
                    {
                        ErroresSemanticos.Add($"Error semántico en línea {_tokenActual?.Linea}: Tipo '{tipo}' no permitido. Solo se aceptan INT o FLOAT.");
                    }

                    foreach (var v in vars)
                    {
                        if (!tablaSimbolosDetallada.ContainsKey(v.Nombre))
                        {
                            tablaSimbolosDetallada[v.Nombre] = (tipo, v.Linea);
                        }
                        else
                        {
                            ErroresSemanticos.Add($"Error semántico en línea {v.Linea}: La variable '{v.Nombre}' ya fue declarada.");
                        }
                    }

                    MatchTipo(TKN_PUNTOYCOMA, "Se esperaba ';' después de declaración de variable");
                }
            }
        }

        private void ParserTipo()
        {
            if (_tokenActual != null && (_tokenActual.Tipo == TKN_INT || _tokenActual.Tipo == TKN_FLOAT))
            {
                Avanzar();
            }
            else
            {
                throw new Exception($"Error sintáctico en línea {_tokenActual?.Linea}: Se esperaba un tipo de dato válido (INT o FLOAT).");
            }
        }

        private void ParserBloque()
        {
            MatchTipo(TKN_BEGIN, "Se esperaba 'BEGIN'");
            ParserInstrucciones();
            MatchTipo(TKN_END, "Se esperaba 'END'");
        }

        private void ParserInstrucciones()
        {
            ParserInstruccion();

            while (_tokenActual != null && _tokenActual.Tipo == TKN_PUNTOYCOMA)
            {
                Avanzar(); // consumir ;

                if (_tokenActual != null && _tokenActual.Tipo != TKN_END)
                {
                    ParserInstruccion();
                }
            }
        }

        private void ParserInstruccion()
        {
            if (_tokenActual == null) return;

            // ==========================
            // ASIGNACIÓN
            // ==========================
            if (_tokenActual.Tipo == TKN_ID)
            {
                int lineaAsignacion = _tokenActual.Linea;
                string nombreVar = _tokenActual.Lexema;

                Avanzar();
                MatchLexema(":=", "Se esperaba ':=' en asignación");

                if (!tablaSimbolosDetallada.ContainsKey(nombreVar))
                {
                    ErroresSemanticos.Add($"Error semántico en línea {lineaAsignacion}: La variable '{nombreVar}' no ha sido declarada.");
                }

                string tipoExpresion = ParserExpresion();

                if (tablaSimbolosDetallada.ContainsKey(nombreVar))
                {
                    string tipoVar = tablaSimbolosDetallada[nombreVar].Tipo;

                    if (tipoVar == "INT" && tipoExpresion == "FLOAT")
                    {
                        ErroresSemanticos.Add($"Error semántico en línea {lineaAsignacion}: No se puede asignar un valor FLOAT a la variable '{nombreVar}' de tipo INT.");
                    }
                }
            }

            // ==========================
            // IF
            // ==========================
            else if (_tokenActual.Tipo == TKN_IF)
            {
                Avanzar();
                ParserExpresion();
                MatchTipo(TKN_THEN, "Se esperaba 'THEN'");
                ParserInstruccion();

                if (_tokenActual != null && _tokenActual.Tipo == TKN_ELSE)
                {
                    Avanzar();
                    ParserInstruccion();
                }
            }

            // ==========================
            // WRITE / WRITELN / PRINT
            // ==========================
            else if (_tokenActual.Tipo == 109 || _tokenActual.Tipo == 110 || _tokenActual.Tipo == 103)
            {
                Avanzar();
                MatchLexema("(", "Se esperaba '(' en función de impresión");

                ParserExpresion();

                while (_tokenActual != null && _tokenActual.Tipo == TKN_COMA)
                {
                    Avanzar();
                    ParserExpresion();
                }

                MatchLexema(")", "Se esperaba ')' en función de impresión");
            }

            // ==========================
            // BLOQUE BEGIN ... END
            // ==========================
            else if (_tokenActual.Tipo == TKN_BEGIN)
            {
                ParserBloque();
            }

            // ==========================
            // ERROR
            // ==========================
            else
            {
                Errores.Add($"Instrucción no reconocida en línea {_tokenActual.Linea} (Encontrado: {_tokenActual.Lexema})");
                Avanzar();
            }
        }

        // ==========================================================
        // EXPRESIONES CON TIPOS
        // ==========================================================

        private string ParserExpresion()
        {
            string tipoIzq = ParserTermino();

            while (_tokenActual != null && (
                   _tokenActual.Lexema == "+" || _tokenActual.Lexema == "-" ||
                   _tokenActual.Lexema == "=" || _tokenActual.Lexema == ">" ||
                   _tokenActual.Lexema == "<" || _tokenActual.Lexema == ">=" ||
                   _tokenActual.Lexema == "<=" || _tokenActual.Lexema == "<>"))
            {
                Avanzar();
                string tipoDer = ParserTermino();

                if (tipoIzq == "FLOAT" || tipoDer == "FLOAT")
                    tipoIzq = "FLOAT";
                else
                    tipoIzq = "INT";
            }

            return tipoIzq;
        }

        private string ParserTermino()
        {
            string tipo = ParserFactor();

            while (_tokenActual != null && (_tokenActual.Lexema == "*" || _tokenActual.Lexema == "/"))
            {
                Avanzar();
                string tipo2 = ParserFactor();

                if (tipo == "FLOAT" || tipo2 == "FLOAT")
                    tipo = "FLOAT";
                else
                    tipo = "INT";
            }

            return tipo;
        }

        private string ParserFactor()
        {
            if (_tokenActual == null) return "INT";

            if (_tokenActual.Tipo == TKN_ID)
            {
                string nombreVar = _tokenActual.Lexema;
                int linea = _tokenActual.Linea;

                if (!tablaSimbolosDetallada.ContainsKey(nombreVar))
                {
                    ErroresSemanticos.Add($"Error semántico en línea {linea}: La variable '{nombreVar}' no ha sido declarada.");
                    Avanzar();
                    return "INT";
                }

                string tipo = tablaSimbolosDetallada[nombreVar].Tipo;
                Avanzar();
                return tipo;
            }
            else if (_tokenActual.Tipo == TKN_ENTERO)
            {
                Avanzar();
                return "INT";
            }
            else if (_tokenActual.Tipo == TKN_REAL)
            {
                Avanzar();
                return "FLOAT";
            }
            else if (_tokenActual.Lexema == "(")
            {
                Avanzar();
                string tipo = ParserExpresion();
                MatchLexema(")", "Se esperaba ')' en expresión");
                return tipo;
            }
            else
            {
                Errores.Add($"Error sintáctico en línea {_tokenActual.Linea}: Se esperaba un FACTOR pero se encontró {_tokenActual.Lexema}");
                Avanzar();
                return "INT";
            }
        }
    }
}