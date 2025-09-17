using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataSerializers;
using System.Net.Mail;
using System.Net;
using System.Configuration;
using System.Text.RegularExpressions;


namespace GestorEstudiantes
{
    public partial class Form1 : Form
    {
        string rutaFichaActual = "";


        List<string[]> estudiantesMemoria = new List<string[]>(); // Almacena los registros en memoria
        string rutaArchivo = "estudiantes.csv"; // Ruta de tu archivo CSV

        public Form1()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            // Asigna destino, asunto y cuerpo desde los TextBox de tu formulario
            string destino = txtEmailDestino.Text.Trim();
            string asunto = txtAsunto.Text.Trim();
            string cuerpo = txtCuerpo.Text.Trim();

            if (string.IsNullOrEmpty(rutaFichaActual) || !System.IO.File.Exists(rutaFichaActual))
            {
                MessageBox.Show("No se ha generado la ficha del estudiante. Genera la ficha antes de enviar el correo.");
                return;
            }

            try
            {
                // Lee datos SMTP desde app.config
                string usuario = ConfigurationManager.AppSettings["smtpUser"];
                string pass = ConfigurationManager.AppSettings["smtpPass"];
                string host = ConfigurationManager.AppSettings["smtpHost"];
                int port = int.Parse(ConfigurationManager.AppSettings["smtpPort"]);

                using (MailMessage mensaje = new MailMessage(usuario, destino, asunto, cuerpo))
                {
                    mensaje.Attachments.Add(new Attachment(rutaFichaActual));
                    using (SmtpClient cliente = new SmtpClient(host, port))
                    {
                        cliente.EnableSsl = true;
                        cliente.Credentials = new NetworkCredential(usuario, pass);
                        cliente.Send(mensaje);
                    }
                }
                lstLog.Items.Add("Correo enviado con la ficha adjunta.");
                MessageBox.Show("Correo enviado exitosamente.");
            }
            catch (Exception ex)
            {
                lstLog.Items.Add($"Error enviando correo: {ex.Message}");
                MessageBox.Show("Error enviando correo: " + ex.Message);
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtNota1.Text) ||
                string.IsNullOrWhiteSpace(txtNota2.Text) ||
                string.IsNullOrWhiteSpace(txtNota3.Text))
            {
                MessageBox.Show("Faltan campos obligatorios.");
                return;
            }

            // Verifica género
            string genero = rbMasculino.Checked ? "Masculino" : (rbFemenino.Checked ? "Femenino" : "");
            if (string.IsNullOrEmpty(genero))
            {
                MessageBox.Show("Debes seleccionar el género.");
                return;
            }

            // Actividades seleccionadas
            List<string> actividades = new List<string>();
            if (chkDeportes.Checked) actividades.Add("Deportes");
            if (chkMusica.Checked) actividades.Add("Música");
            if (chkArte.Checked) actividades.Add("Arte");

            // Crear registro
            string[] fila = new string[]
            {
        txtNombre.Text.Trim(),
        txtEdad.Text.Trim(),
        txtNota1.Text.Trim(),
        txtNota2.Text.Trim(),
        txtNota3.Text.Trim(),
        genero,
        string.Join(";", actividades)
            };

            estudiantesMemoria.Add(fila);
            ActualizarVisualizacion();
            LimpiarRegistro();
        }

        private void ActualizarVisualizacion()
        {
            // DataGridView
            var dt = new DataTable();
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Edad");
            dt.Columns.Add("Nota1");
            dt.Columns.Add("Nota2");
            dt.Columns.Add("Nota3");
            dt.Columns.Add("Género");
            dt.Columns.Add("Actividades");

            foreach (var f in estudiantesMemoria)
                dt.Rows.Add(f);

            dgvDatos.DataSource = dt;

            // ListBox de nombres
            lstNombres.Items.Clear();
            foreach (var f in estudiantesMemoria)
                lstNombres.Items.Add(f[0]); // Nombre
        }
        private void LimpiarRegistro()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
            chkDeportes.Checked = false;
            chkMusica.Checked = false;
            chkArte.Checked = false;
        }

        private void btnCargarCsv_Click(object sender, EventArgs e)
        {
            try
            {
                estudiantesMemoria = CsvSerializer.LeerCsv(rutaArchivo);
                ActualizarVisualizacion();
                MessageBox.Show("Archivo cargado con DLL correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGuardarCsv_Click(object sender, EventArgs e)
        {
            try
            {
                CsvSerializer.GuardarCsv(rutaArchivo, estudiantesMemoria);
                MessageBox.Show("Archivo guardado con DLL correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
            {
                int index = dgvDatos.CurrentRow.Index;
                MostrarDetalles(index);
            }
        }


        private void lstNombres_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstNombres.SelectedIndex;
            MostrarDetalles(index);
        }

        private void MostrarDetalles(int index)
        {
            if (index < 0 || index >= estudiantesMemoria.Count)
                return;

            var datos = estudiantesMemoria[index];
            txtNombre.Text = datos[0];
            txtEdad.Text = datos[1];
            txtNota1.Text = datos[2];
            txtNota2.Text = datos[3];
            txtNota3.Text = datos[4];
            rbMasculino.Checked = datos[5] == "Masculino";
            rbFemenino.Checked = datos[5] == "Femenino";
            chkDeportes.Checked = datos[6].Contains("Deportes");
            chkMusica.Checked = datos[6].Contains("Música");
            chkArte.Checked = datos[6].Contains("Arte");
            ActualizarEstadoPictureBox(datos); 
        }



        private float ConvertirNota(string notaStr)
        {
            // Reemplaza decimal punto por coma para que TryParse funcione en culturas que usan coma
            string ajuste = notaStr.Replace('.', ',');

            if (float.TryParse(ajuste, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.CurrentCulture, out float nota))
            {
                return nota;
            }
            else
            {
                // Opcional: lanzar excepción, retornar -1 o 0 según convenga
                return -1f;
            }
        }


        private void ActualizarEstadoPictureBox(string[] datos)
        {
            float nota1 = ConvertirNota(datos[2]);
            float nota2 = ConvertirNota(datos[3]);
            float nota3 = ConvertirNota(datos[4]);

            if (nota1 < 0 || nota2 < 0 || nota3 < 0)
            {
                pictureBoxEstado.Image = null; // o imagen default
                return;
            }

            float promedio = (nota1 + nota2 + nota3) / 3f;

            pictureBoxEstado.Image = (promedio >= 3f) ? Properties.Resources.aprobado : Properties.Resources.reprobado;
        }



        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();
            bool encontrado = false;

            for (int i = 0; i < estudiantesMemoria.Count; i++)
            {
                // Buscar en el nombre
                if (estudiantesMemoria[i][0].ToLower().Contains(busqueda))
                {
                    lstNombres.SelectedIndex = i;
                    dgvDatos.CurrentCell = dgvDatos.Rows[i].Cells[0]; // Selecciona la celda de nombre
                    MostrarDetalles(i);
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                MessageBox.Show("No se encontró el estudiante.");
            }
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            int index = lstNombres.SelectedIndex;
            if (index < 0 || index >= estudiantesMemoria.Count)
            {
                MessageBox.Show("Seleccione un estudiante para guardar cambios.");
                return;
            }

            // Validar campos si es necesario aquí

            estudiantesMemoria[index][0] = txtNombre.Text.Trim();
            estudiantesMemoria[index][1] = txtEdad.Text.Trim();
            estudiantesMemoria[index][2] = txtNota1.Text.Trim();
            estudiantesMemoria[index][3] = txtNota2.Text.Trim();
            estudiantesMemoria[index][4] = txtNota3.Text.Trim();

            string genero = rbMasculino.Checked ? "Masculino" : "Femenino";
            estudiantesMemoria[index][5] = genero;

            List<string> actividades = new List<string>();
            if (chkDeportes.Checked) actividades.Add("Deportes");
            if (chkMusica.Checked) actividades.Add("Música");
            if (chkArte.Checked) actividades.Add("Arte");

            estudiantesMemoria[index][6] = string.Join(";", actividades);

            // Refrescar vistas para reflejar cambios
            ActualizarVisualizacion();

            MessageBox.Show("Cambios guardados correctamente.");
        }


        private void dgvDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = lstNombres.SelectedIndex;
            if (i < 0 || i >= estudiantesMemoria.Count)
            {
                MessageBox.Show("Selecciona un estudiante.");
                return;
            }

            estudiantesMemoria[i][0] = txtNombre.Text;
            estudiantesMemoria[i][1] = txtEdad.Text;
            estudiantesMemoria[i][2] = txtNota1.Text;
            estudiantesMemoria[i][3] = txtNota2.Text;
            estudiantesMemoria[i][4] = txtNota3.Text;
            estudiantesMemoria[i][5] = rbMasculino.Checked ? "Masculino" : "Femenino";
            estudiantesMemoria[i][6] = (chkDeportes.Checked ? "Deportes;" : "") +
                                       (chkMusica.Checked ? "Música;" : "") +
                                       (chkArte.Checked ? "Arte" : "");

            ActualizarVisualizacion();
            MessageBox.Show("Datos modificados.");
        }

        private void lstNombres_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            int index = lstNombres.SelectedIndex;
            MostrarDetalles(index);
        }
        private string GenerarFichaEstudiante(int index)
        {
            if (index < 0 || index >= estudiantesMemoria.Count)
                return null;

            var datos = estudiantesMemoria[index];
            string contenido = $"Ficha del Estudiante\n\n" +
                              $"Nombre: {datos[0]}\n" +
                              $"Edad: {datos[1]}\n" +
                              $"Nota 1: {datos[2]}\n" +
                              $"Nota 2: {datos[3]}\n" +
                              $"Nota 3: {datos[4]}\n" +
                              $"Género: {datos[5]}\n" +
                              $"Actividades: {datos[6]}\n";

            // Guarda el archivo en la carpeta de la aplicación y siempre usa el mismo nombre para sobrescribir
            string rutaFicha = "ficha_estudiante_seleccionado.txt";
            System.IO.File.WriteAllText(rutaFicha, contenido);

            return rutaFicha;
        }

        private void btnGenerarFicha_Click_1(object sender, EventArgs e)
        {
            int index = lstNombres.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Seleccione un estudiante para generar la ficha.");
                return;
            }

            rutaFichaActual = GenerarFichaEstudiante(index);
            if (!string.IsNullOrEmpty(rutaFichaActual))
            {
                lstLog.Items.Add($"Ficha generada para {estudiantesMemoria[index][0]} en: {rutaFichaActual}");
                MessageBox.Show($"Ficha generada correctamente en:\n{rutaFichaActual}");
            }
            else
            {
                lstLog.Items.Add("Error generando ficha.");
                MessageBox.Show("Error generando ficha.");
            }
        }

        private void dgvDatos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvDatos.Rows[e.RowIndex];

            estudiantesMemoria[e.RowIndex][0] = row.Cells["Nombre"].Value?.ToString() ?? "";
            estudiantesMemoria[e.RowIndex][1] = row.Cells["Edad"].Value?.ToString() ?? "";
            estudiantesMemoria[e.RowIndex][2] = row.Cells["Nota1"].Value?.ToString() ?? "";
            estudiantesMemoria[e.RowIndex][3] = row.Cells["Nota2"].Value?.ToString() ?? "";
            estudiantesMemoria[e.RowIndex][4] = row.Cells["Nota3"].Value?.ToString() ?? "";
            estudiantesMemoria[e.RowIndex][5] = row.Cells["Género"].Value?.ToString() ?? "";
            estudiantesMemoria[e.RowIndex][6] = row.Cells["Actividades"].Value?.ToString() ?? "";

            // Opcional: Actualizar controles si quieres sincronizar la selección
        }

    }
}

