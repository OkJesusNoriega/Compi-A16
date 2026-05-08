using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Compilador;
using Compilador.UI;

namespace Compilador.UI.Forms
{
    public partial class FrmCompilador : Form
    {
        private RichTextBox txtEditor;
        private Panel pnlLineNumbers;
        private bool isDarkTheme = false;

        public FrmCompilador()
        {
            InitializeComponent();
            InicializarEditor();
            AplicarTemaClaro();

            btnTema.Click += BtnTema_Click;
            btnCompilar.Click += btnCompilar_Click;

            // TABLA DE SÍMBOLOS: Nombre | Tipo | Línea
            gridSimbolos.Columns.Clear();
            gridSimbolos.Columns.Add("Nombre", "Nombre");
            gridSimbolos.Columns.Add("Tipo", "Tipo");
            gridSimbolos.Columns.Add("Linea", "Línea");
        }

        private void InicializarEditor()
        {
            pnlLineNumbers = new Panel
            {
                Dock = DockStyle.Left,
                Width = 50
            };
            pnlLineNumbers.Paint += PnlLineNumbers_Paint;

            txtEditor = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 11F),
                WordWrap = false,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            txtEditor.VScroll += (s, e) => pnlLineNumbers.Invalidate();
            txtEditor.TextChanged += (s, e) => pnlLineNumbers.Invalidate();
            txtEditor.Resize += (s, e) => pnlLineNumbers.Invalidate();

            splitEditor.Panel1.Controls.Add(txtEditor);
            splitEditor.Panel1.Controls.Add(pnlLineNumbers);
        }

        private void PnlLineNumbers_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(pnlLineNumbers.BackColor);

            int firstLine = txtEditor.GetLineFromCharIndex(
                txtEditor.GetCharIndexFromPosition(new Point(0, 0)));

            int lastLine = txtEditor.GetLineFromCharIndex(
                txtEditor.GetCharIndexFromPosition(
                    new Point(0, txtEditor.Height)));

            int lineHeight = txtEditor.Font.Height;
            int y = 2;

            for (int i = firstLine; i <= lastLine + 1; i++)
            {
                string line = (i + 1).ToString();
                SizeF size = e.Graphics.MeasureString(line, txtEditor.Font);

                e.Graphics.DrawString(
                    line,
                    txtEditor.Font,
                    Brushes.Gray,
                    pnlLineNumbers.Width - size.Width - 5,
                    y
                );

                y += lineHeight;
            }
        }

        private void BtnTema_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;

            if (isDarkTheme)
                AplicarTemaOscuro();
            else
                AplicarTemaClaro();
        }

        private void AplicarTemaClaro()
        {
            txtEditor.BackColor = Color.White;
            txtEditor.ForeColor = Color.Black;
            txtTokens.BackColor = Color.White;
            txtTokens.ForeColor = Color.Black;
            txtEstatus.BackColor = Color.White;
            txtEstatus.ForeColor = Color.Black;
            gridSimbolos.BackgroundColor = Color.White;
            gridSimbolos.DefaultCellStyle.BackColor = Color.White;
            gridSimbolos.DefaultCellStyle.ForeColor = Color.Black;
            pnlLineNumbers.BackColor = Color.FromArgb(245, 245, 245);
        }

        private void AplicarTemaOscuro()
        {
            txtEditor.BackColor = Color.FromArgb(30, 30, 30);
            txtEditor.ForeColor = Color.Gainsboro;
            txtTokens.BackColor = Color.FromArgb(30, 30, 30);
            txtTokens.ForeColor = Color.Gainsboro;
            txtEstatus.BackColor = Color.FromArgb(30, 30, 30);
            txtEstatus.ForeColor = Color.Gainsboro;
            gridSimbolos.BackgroundColor = Color.FromArgb(30, 30, 30);
            gridSimbolos.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            gridSimbolos.DefaultCellStyle.ForeColor = Color.Gainsboro;
            pnlLineNumbers.BackColor = Color.FromArgb(45, 45, 48);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            txtEditor.Clear();
            txtTokens.Clear();
            txtEstatus.Clear();
            gridSimbolos.Rows.Clear();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Todos (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                limpiar();
                txtEditor.Text = File.ReadAllText(openFileDialog1.FileName);
                txtEstatus.AppendText("Archivo abierto\n");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Todos (*.*)|*.*";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, txtEditor.Text);
                txtEstatus.AppendText("Archivo guardado\n");
            }
        }

        // ==========================================================
        // COMPILAR
        // ==========================================================
        private void btnCompilar_Click(object sender, EventArgs e)
        {
            try
            {
                string[] lineas = txtEditor.Lines;

                txtTokens.Clear();
                txtEstatus.Clear();
                gridSimbolos.Rows.Clear();

                AnalizadorLexico analizadorLexico = new AnalizadorLexico();
                List<Token> todosTokens = new List<Token>();

                txtEstatus.AppendText("Fase 1 [Léxico] INICIADO\n");

                // --- Análisis léxico ---
                for (int i = 0; i < lineas.Length; i++)
                {
                    int numLinea = i + 1;
                    var tokensLinea = analizadorLexico.ProcesarLinea(lineas[i], numLinea);

                    if (tokensLinea.Count > 0)
                    {
                        string salida = "[" + numLinea + "] ";

                        foreach (var token in tokensLinea)
                        {
                            // Mostrar solo el número de token como en la imagen
                            salida += token.Tipo + " ";

                            // Guardar token para análisis sintáctico
                            todosTokens.Add(token);
                        }

                        txtTokens.AppendText(salida.Trim() + Environment.NewLine);
                    }
                }

                txtEstatus.AppendText("Ha iniciado el analizador léxico\n");
                txtEstatus.AppendText("Analisis Léxico finalizado con éxito\n");

                // --- Análisis sintáctico + semántico ---
                txtEstatus.AppendText("Fase 2 [Sintáctico] INICIADO\n");

                AnalizadorSintactico analizadorSintactico = new AnalizadorSintactico();
                analizadorSintactico.Parse(todosTokens);

                // Errores sintácticos
                if (analizadorSintactico.Errores.Count > 0)
                {
                    foreach (var err in analizadorSintactico.Errores)
                    {
                        txtEstatus.AppendText(err + Environment.NewLine);
                    }
                }

                // Errores semánticos
                if (analizadorSintactico.ErroresSemanticos.Count > 0)
                {
                    foreach (var err in analizadorSintactico.ErroresSemanticos)
                    {
                        txtEstatus.AppendText(err + Environment.NewLine);
                    }
                }

                // --- Mostrar tabla de símbolos ---
                var tabla = analizadorSintactico.ObtenerTablaSimbolos();

                foreach (var item in tabla)
                {
                    string nombre = item.Key;
                    string tipo = item.Value.Tipo;
                    int linea = item.Value.Linea;

                    gridSimbolos.Rows.Add(nombre, tipo, linea);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}