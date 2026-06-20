using System;
using System.Drawing;
using System.Linq; // Agregado para poder limpiar líneas vacías
using System.Windows.Forms;

namespace Transformador
{
    public partial class VistaMapas : Form
    {
        public VistaMapas()
        {
            InitializeComponent();
        }

        private void btnSubir_Click(object sender, EventArgs e)
        {


            var (LineasEsperado, LineasEnviado) = Archivo.LeerMapasDesdeArchivo();
            if (LineasEnviado == null || LineasEnviado == null)
            {
                return;
            }
            dgvMEsperado.CurrentCellChanged -= Grid_CurrentCellChanged;
            dgvMEnviado.CurrentCellChanged -= Grid_CurrentCellChanged;

            CargarMapaEspecifico(LineasEsperado, dgvMEsperado);
            CargarMapaEspecifico(LineasEnviado, dgvMEnviado, LineasEsperado);

            dgvMEsperado.CurrentCellChanged += Grid_CurrentCellChanged;
            dgvMEnviado.CurrentCellChanged += Grid_CurrentCellChanged;

            VistaMapas.ActiveForm.Text = $"Mapa: {Archivo.nameFile}";

        }

        /// <summary>
        /// Sincroniza la celda seleccionada entre dgvMEsperado y dgvMEnviado en tiempo real.
        /// </summary>
        string nombrearchivo = null;
        private void Grid_CurrentCellChanged(object sender, EventArgs e)
        {
            DataGridView gridOrigen = (DataGridView)sender;

            DataGridView gridDestino = (gridOrigen == dgvMEsperado) ? dgvMEnviado : dgvMEsperado;

            if (gridOrigen.CurrentCell != null && gridDestino.Rows.Count > 0 && gridDestino.Columns.Count > 0)
            {
                int fila = gridOrigen.CurrentCell.RowIndex;
                int columna = gridOrigen.CurrentCell.ColumnIndex;

                if (fila < gridDestino.Rows.Count && columna < gridDestino.Columns.Count)
                {
                    gridDestino.CurrentCellChanged -= Grid_CurrentCellChanged;

                    gridDestino.CurrentCell = gridDestino.Rows[fila].Cells[columna];

                    gridDestino.CurrentCellChanged += Grid_CurrentCellChanged;
                }
            }
        }

        /// <summary>
        /// Recibe directamente las líneas de texto y las dibuja en el grid.
        /// </summary>
        private void CargarMapaEspecifico(string[] lineasBrutas, DataGridView dgv, string[] lineasBaseComparacion = null)
        {
            string[] lineas = lineasBrutas.Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

            if (lineas == null || lineas.Length == 0)
            {
                dgv.Rows.Clear();
                dgv.Columns.Clear();
                return;
            }

            int filas = lineas.Length;
            int columnasMaximas = 0;

            for (int f = 0; f < filas; f++)
            {
                if (lineas[f].Length > columnasMaximas)
                {
                    columnasMaximas = lineas[f].Length;
                }
            }

            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersVisible = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;

            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null, dgv, new object[] { true });

            int dimensionCelda = 18;

            for (int c = 0; c < columnasMaximas; c++)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.Width = dimensionCelda;
                dgv.Columns.Add(col);
            }

            for (int f = 0; f < filas; f++)
            {
                dgv.Rows.Add();
                dgv.Rows[f].Height = dimensionCelda;

                string lineaActual = lineas[f];

                string[] lineasEsperadasFiltradas = lineasBaseComparacion?.Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

                for (int c = 0; c < columnasMaximas; c++)
                {
                    DataGridViewCell celda = dgv.Rows[f].Cells[c];

                    if (c < lineaActual.Length)
                    {
                        char caracterActual = lineaActual[c];
                        celda.Value = caracterActual.ToString();

                        bool esError = false;
                        if (lineasEsperadasFiltradas != null)
                        {
                            if (f < lineasEsperadasFiltradas.Length && c < lineasEsperadasFiltradas[f].Length)
                            {
                                char caracterEsperado = lineasEsperadasFiltradas[f][c];

                                if (caracterActual != caracterEsperado)
                                {
                                    esError = true;
                                }
                            }
                            else
                            {
                                esError = true;
                            }
                        }

                        if (esError)
                        {
                            celda.Style.BackColor = Color.Red;
                            celda.Style.ForeColor = Color.White;
                            celda.Style.Font = new Font(dgv.Font, FontStyle.Bold);
                        }
                        else
                        {
                            PintarCeldaSegunCaracter(celda, caracterActual);
                        }
                    }
                    else
                    {
                        celda.Value = "";
                        celda.Style.BackColor = Color.Black;
                        celda.Style.ForeColor = Color.Black;
                    }
                }
            }
            dgv.ClearSelection();
        }

        private void PintarCeldaSegunCaracter(DataGridViewCell celda, char caracter)
        {
            switch (caracter)
            {
                case '0':
                    celda.Style.BackColor = Color.White;
                    celda.Style.ForeColor = Color.FromArgb(240, 240, 240);
                    break;
                case '1':
                    celda.Style.BackColor = Color.LightSkyBlue;
                    celda.Style.ForeColor = Color.DarkBlue;
                    break;
                case '2':
                    celda.Style.BackColor = Color.Black;
                    celda.Style.ForeColor = Color.White;
                    break;
                case '3':
                    celda.Style.BackColor = Color.SaddleBrown;
                    celda.Style.ForeColor = Color.White;
                    break;
                case 'b':
                    celda.Style.BackColor = Color.DarkBlue;
                    celda.Style.ForeColor = Color.White;
                    break;
                case '4':
                    celda.Style.BackColor = Color.DimGray;
                    celda.Style.ForeColor = Color.White;
                    break;
                case 'p':
                    celda.Style.BackColor = Color.MediumPurple;
                    celda.Style.ForeColor = Color.Black;
                    break;
                case '5':
                    celda.Style.BackColor = Color.ForestGreen;
                    celda.Style.ForeColor = Color.White;
                    break;
                case '*':
                    celda.Style.BackColor = Color.FromArgb(235, 235, 235);
                    celda.Style.ForeColor = Color.DarkRed;
                    break;
                default:
                    celda.Style.BackColor = Color.Orange;
                    celda.Style.ForeColor = Color.Black;
                    celda.Style.Font = new Font(celda.DataGridView.Font, FontStyle.Bold);
                    break;
            }
        }
        //Sincronización de scroll entre ambos DataGridView para mantener la vista alineada.
        private void dgvMEsperado_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.VerticalScroll)
            {
                dgvMEnviado.FirstDisplayedScrollingRowIndex = dgvMEsperado.FirstDisplayedScrollingRowIndex;
            }
            else if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
            {
                dgvMEnviado.FirstDisplayedScrollingColumnIndex = dgvMEsperado.FirstDisplayedScrollingColumnIndex;
            }
        }

        private void dgvMEnviado_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.VerticalScroll)
            {
                if (dgvMEsperado.FirstDisplayedScrollingRowIndex >= 0)
                {
                    dgvMEnviado.FirstDisplayedScrollingRowIndex = dgvMEsperado.FirstDisplayedScrollingRowIndex;
                }
            }
            else if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
            {
                if (dgvMEsperado.FirstDisplayedScrollingColumnIndex >= 0)
                {
                    dgvMEnviado.FirstDisplayedScrollingColumnIndex = dgvMEsperado.FirstDisplayedScrollingColumnIndex;
                }
            }
        }

        

        private void VistaMapas_Load(object sender, EventArgs e)
        {
            dgvMEsperado.MouseWheel += Dgv_MouseWheelZoom;
            dgvMEnviado.MouseWheel += Dgv_MouseWheelZoom;
        }
        private void Dgv_MouseWheelZoom(object sender, MouseEventArgs e)
        {
            
            if (ModifierKeys.HasFlag(Keys.Control))
            {
                // Bloqueamos el scroll vertical 
                if (e is HandledMouseEventArgs hme)
                {
                    hme.Handled = true;
                }

                DataGridView dgv = sender as DataGridView;
                if (dgv == null || dgv.Columns.Count == 0) return;

                //Que celda está bajo el cursor para centrar el zoom
                var hitTest = dgv.HitTest(e.X, e.Y);
                int filaHover = hitTest.RowIndex;
                int colHover = hitTest.ColumnIndex;

                
                int tamanoActual = dgvMEsperado.Columns[0].Width; 
                int paso = 1; // Velocidad del zoom (cuántos píxeles cambia por cada giro de la rueda)

                
                int nuevoTamano = (e.Delta > 0) ? tamanoActual + paso : tamanoActual - paso;

                // límites mínimos y máximos para que no desaparezca ni se vuelva gigante
                if (nuevoTamano < 5) nuevoTamano = 5;
                if (nuevoTamano > 40) nuevoTamano = 40; // Ajusta este máximo a tu gusto
                if (nuevoTamano == tamanoActual) return;

                
                dgvMEsperado.SuspendLayout();
                dgvMEnviado.SuspendLayout();

                for (int i = 0; i < dgvMEsperado.Columns.Count; i++) dgvMEsperado.Columns[i].Width = nuevoTamano;
                for (int i = 0; i < dgvMEnviado.Columns.Count; i++) dgvMEnviado.Columns[i].Width = nuevoTamano;
                for (int i = 0; i < dgvMEsperado.Rows.Count; i++) dgvMEsperado.Rows[i].Height = nuevoTamano;
                for (int i = 0; i < dgvMEnviado.Rows.Count; i++) dgvMEnviado.Rows[i].Height = nuevoTamano;

                dgvMEsperado.ResumeLayout();
                dgvMEnviado.ResumeLayout();

                
                if (filaHover >= 0 && colHover >= 0)
                {
                    
                    int offsetFilas = e.Y / nuevoTamano;
                    int offsetCols = e.X / nuevoTamano;

                    
                    int nuevaFilaPrimera = Math.Max(0, filaHover - offsetFilas);
                    int nuevaColPrimera = Math.Max(0, colHover - offsetCols);

                    try
                    {
                        
                        dgvMEsperado.FirstDisplayedScrollingRowIndex = nuevaFilaPrimera;
                        dgvMEsperado.FirstDisplayedScrollingColumnIndex = nuevaColPrimera;

                        dgvMEnviado.FirstDisplayedScrollingRowIndex = nuevaFilaPrimera;
                        dgvMEnviado.FirstDisplayedScrollingColumnIndex = nuevaColPrimera;
                    }
                    catch
                    {
                        MessageBox.Show("No se pudo centrar el zoom en la posición del cursor. Intenta acercar o alejar un poco más para ajustar la vista.", "Zoom", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}