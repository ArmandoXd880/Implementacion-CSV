using System;
using System.IO;
using System.Windows.Forms;

namespace Implementacion_CSV
{
    public partial class Form1 : Form
    {
        string rutaArchivoActual = "";

        public Form1()
        {
            InitializeComponent();
        }
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrirArchivo = new OpenFileDialog();
            abrirArchivo.Filter = "Archivos CSV (*.csv)|*.csv";

            if (abrirArchivo.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = abrirArchivo.FileName;

                dgvDatos.Rows.Clear();
                dgvDatos.Columns.Clear();

                string[] lineas = File.ReadAllLines(rutaArchivoActual);

                if (lineas.Length > 0)
                {
                    string[] encabezados = lineas[0].Split(',');
                    foreach (string titulo in encabezados)
                    {
                        dgvDatos.Columns.Add(titulo, titulo);
                    }

                    for (int i = 1; i < lineas.Length; i++)
                    {
                        string[] filaDatos = lineas[i].Split(',');
                        dgvDatos.Rows.Add(filaDatos);
                    }
                }
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual == "")
            {
                MessageBox.Show("Primero abre un archivo para modificarlo.");
                return;
            }

            try
            {
                using (StreamWriter escritor = new StreamWriter(rutaArchivoActual))
                {
                    for (int i = 0; i < dgvDatos.Columns.Count; i++)
                    {
                        escritor.Write(dgvDatos.Columns[i].HeaderText);
                        if (i < dgvDatos.Columns.Count - 1) escritor.Write(",");
                    }
                    escritor.WriteLine();

                    foreach (DataGridViewRow fila in dgvDatos.Rows)
                    {
                        if (!fila.IsNewRow)
                        {
                            for (int i = 0; i < dgvDatos.Columns.Count; i++)
                            {
                                escritor.Write(fila.Cells[i].Value);
                                if (i < dgvDatos.Columns.Count - 1) escritor.Write(",");
                            }
                            escritor.WriteLine();
                        }
                    }
                }
                MessageBox.Show("Archivo modificado y guardado con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hubo un error al guardar: " + ex.Message);
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual == "") return;

            SaveFileDialog guardarCopia = new SaveFileDialog();
            guardarCopia.Filter = "Archivos CSV (*.csv)|*.csv";
            guardarCopia.Title = "¿Dónde quieres guardar la copia?";

            if (guardarCopia.ShowDialog() == DialogResult.OK)
            {
                File.Copy(rutaArchivoActual, guardarCopia.FileName, true);
                MessageBox.Show("Copia creada en tu computadora.");
            }
        }
        private void btnMover_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual == "") return;

            SaveFileDialog moverArchivo = new SaveFileDialog();
            moverArchivo.Filter = "Archivos CSV (*.csv)|*.csv";
            moverArchivo.Title = "¿A dónde quieres mover el archivo?";

            if (moverArchivo.ShowDialog() == DialogResult.OK)
            {
                File.Move(rutaArchivoActual, moverArchivo.FileName);
                rutaArchivoActual = moverArchivo.FileName;
                MessageBox.Show("Archivo movido de lugar.");
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual != "")
            {
                DialogResult respuesta = MessageBox.Show("¿Estás seguro de que quieres borrar el archivo FÍSICO de tu disco duro?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    File.Delete(rutaArchivoActual);
                    dgvDatos.Rows.Clear();
                    dgvDatos.Columns.Clear();
                    rutaArchivoActual = "";

                    MessageBox.Show("Archivo eliminado para siempre.");
                }
            }
        }
    }
}
