using System;
using System.Windows.Forms;

namespace Vittini_Narelin_BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        private const double NOTA_APROBACION = 70;
        private const double NOTA_RECUPERACION = 60;
        private const int CANTIDAD_PERIODOS = 4;

        private int cantidadAprobadas;
        private int cantidadRecuperacion;
        private int cantidadReprobadas;
        private int cantidadAsignaturas;
        private double sumaPromedios;

        public Form1()
        {
            InitializeComponent();
            CargarAsignaturas();
        }

        private void CargarAsignaturas()
        {
            cmbAsignatura.Items.Add("Matemática");
            cmbAsignatura.Items.Add("Lengua Española");
            cmbAsignatura.Items.Add("Ciencias Naturales");
            cmbAsignatura.Items.Add("Inglés");
            cmbAsignatura.Items.Add("Informática");
            cmbAsignatura.SelectedIndex = -1;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Registrar una asignatura.
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el nombre del estudiante.");
                return;
            }

            if (!rdbMatutina.Checked && !rdbVespertina.Checked && !rdbNocturna.Checked)
            {
                MessageBox.Show("Debe seleccionar una tanda.");
                return;
            }

            if (cmbAsignatura.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una asignatura.");
                return;
            }

            string asignatura = cmbAsignatura.SelectedItem.ToString();
            if (AsignaturaRegistrada(asignatura))
            {
                MessageBox.Show("Esta asignatura ya fue registrada.");
                return;
            }

            // Validar las calificaciones.
            double periodo1;
            double periodo2;
            double periodo3;
            double periodo4;

            if (!double.TryParse(txtPeriodo1.Text, out periodo1) ||
                !double.TryParse(txtPeriodo2.Text, out periodo2) ||
                !double.TryParse(txtPeriodo3.Text, out periodo3) ||
                !double.TryParse(txtPeriodo4.Text, out periodo4))
            {
                MessageBox.Show("Todas las calificaciones deben ser numéricas.");
                return;
            }

            if (periodo1 < 0 || periodo1 > 100 || periodo2 < 0 || periodo2 > 100 ||
                periodo3 < 0 || periodo3 > 100 || periodo4 < 0 || periodo4 > 100)
            {
                MessageBox.Show("Cada calificación debe estar entre 0 y 100.");
                return;
            }

            // Calcular el promedio.
            double promedio = (periodo1 + periodo2 + periodo3 + periodo4) / CANTIDAD_PERIODOS;
            string situacion;

            if (!chkAsistencia.Checked)
            {
                situacion = "Reprobada por asistencia";
                cantidadReprobadas++;
            }
            else if (promedio >= NOTA_APROBACION)
            {
                situacion = "Aprobada";
                cantidadAprobadas++;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                situacion = "En recuperación";
                cantidadRecuperacion++;
            }
            else
            {
                situacion = "Reprobada";
                cantidadReprobadas++;
            }

            lstAsignaturas.Items.Add(asignatura + " - Promedio: " + promedio.ToString("0.00") + " - " + situacion);
            sumaPromedios += promedio;
            cantidadAsignaturas++;
            MessageBox.Show("La asignatura fue registrada correctamente.");
        }

        private bool AsignaturaRegistrada(string asignatura)
        {
            for (int i = 0; i < lstAsignaturas.Items.Count; i++)
            {
                string registro = lstAsignaturas.Items[i].ToString();
                if (registro.StartsWith(asignatura + " -"))
                {
                    return true;
                }
            }

            return false;
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Mostrar el resumen académico.
            if (cantidadAsignaturas == 0)
            {
                MessageBox.Show("Primero debe registrar al menos una asignatura.");
                return;
            }

            double promedioGeneral = sumaPromedios / cantidadAsignaturas;
            string situacionGeneral;

            if (cantidadReprobadas > 0)
            {
                situacionGeneral = "Tiene asignaturas reprobadas";
            }
            else if (cantidadRecuperacion > 0)
            {
                situacionGeneral = "Tiene asignaturas en recuperación";
            }
            else
            {
                situacionGeneral = "Aprobó todas las asignaturas";
            }

            lblPromedioGeneral.Text = "Promedio general: " + promedioGeneral.ToString("0.00");
            lblAprobadas.Text = "Asignaturas aprobadas: " + cantidadAprobadas;
            lblRecuperacion.Text = "Asignaturas en recuperación: " + cantidadRecuperacion;
            lblReprobadas.Text = "Asignaturas reprobadas: " + cantidadReprobadas;
            lblSituacionGeneral.Text = "Situación general: " + situacionGeneral;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar los campos del formulario.
            txtNombre.Clear();
            txtPeriodo1.Clear();
            txtPeriodo2.Clear();
            txtPeriodo3.Clear();
            txtPeriodo4.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;
            rdbNocturna.Checked = false;
            cmbAsignatura.SelectedIndex = -1;
            chkAsistencia.Checked = false;
            lstAsignaturas.Items.Clear();

            cantidadAprobadas = 0;
            cantidadRecuperacion = 0;
            cantidadReprobadas = 0;
            cantidadAsignaturas = 0;
            sumaPromedios = 0;

            lblPromedioGeneral.Text = "Promedio general: -";
            lblAprobadas.Text = "Asignaturas aprobadas: 0";
            lblRecuperacion.Text = "Asignaturas en recuperación: 0";
            lblReprobadas.Text = "Asignaturas reprobadas: 0";
            lblSituacionGeneral.Text = "Situación general: -";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Cerrar la aplicación.
            Application.Exit();
        }
    }
}
