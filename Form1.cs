using System;
using System.Drawing;
using System.Windows.Forms;

namespace Vittini_Narelin_BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        private const double NOTA_APROBACION = 70;
        private const double NOTA_RECUPERACION = 60;
        private const int CANTIDAD_PERIODOS = 4;

        private TextBox txtNombre = new TextBox();
        private RadioButton rdbMatutina = new RadioButton();
        private RadioButton rdbVespertina = new RadioButton();
        private RadioButton rdbNocturna = new RadioButton();
        private ComboBox cmbAsignatura = new ComboBox();
        private TextBox txtPeriodo1 = new TextBox();
        private TextBox txtPeriodo2 = new TextBox();
        private TextBox txtPeriodo3 = new TextBox();
        private TextBox txtPeriodo4 = new TextBox();
        private CheckBox chkAsistencia = new CheckBox();
        private Button btnRegistrar = new Button();
        private Button btnResumen = new Button();
        private Button btnLimpiar = new Button();
        private Button btnSalir = new Button();
        private ListBox lstAsignaturas = new ListBox();
        private Label lblPromedioGeneral = new Label();
        private Label lblAprobadas = new Label();
        private Label lblRecuperacion = new Label();
        private Label lblReprobadas = new Label();
        private Label lblSituacionGeneral = new Label();

        private int cantidadAprobadas;
        private int cantidadRecuperacion;
        private int cantidadReprobadas;
        private int cantidadAsignaturas;
        private double sumaPromedios;

        public Form1()
        {
            InitializeComponent();
            CrearInterfaz();
            CargarAsignaturas();
        }

        private void CrearInterfaz()
        {
            Text = "Boletín de Calificaciones";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 700);
            MinimumSize = new Size(900, 700);
            BackColor = Color.FromArgb(255, 246, 250);
            Font = new Font("Times New Roman", 10, FontStyle.Italic);

            Color colorLilaClaro = Color.FromArgb(238, 226, 248);
            Color colorRosaClaro = Color.FromArgb(252, 230, 240);
            Color colorBoton = Color.FromArgb(207, 177, 225);
            Color colorTextoBoton = Color.FromArgb(70, 45, 80);

            GroupBox grpEstudiante = new GroupBox();
            grpEstudiante.Name = "grpEstudiante";
            grpEstudiante.Text = "Datos del estudiante";
            grpEstudiante.BackColor = colorLilaClaro;
            grpEstudiante.Location = new Point(15, 15);
            grpEstudiante.Size = new Size(870, 115);

            Label lblNombre = CrearEtiqueta("Nombre:", 20, 32);
            lblNombre.Name = "lblNombre";
            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(95, 29);
            txtNombre.Size = new Size(365, 25);

            GroupBox grpTanda = new GroupBox();
            grpTanda.Name = "grpTanda";
            grpTanda.Text = "Tanda";
            grpTanda.BackColor = colorLilaClaro;
            grpTanda.Location = new Point(485, 20);
            grpTanda.Size = new Size(350, 65);

            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Text = "Matutina";
            rdbMatutina.Location = new Point(20, 27);
            rdbMatutina.AutoSize = true;
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.Location = new Point(130, 27);
            rdbVespertina.AutoSize = true;
            rdbNocturna.Name = "rdbNocturna";
            rdbNocturna.Text = "Nocturna";
            rdbNocturna.Location = new Point(255, 27);
            rdbNocturna.AutoSize = true;

            grpTanda.Controls.Add(rdbMatutina);
            grpTanda.Controls.Add(rdbVespertina);
            grpTanda.Controls.Add(rdbNocturna);
            grpEstudiante.Controls.Add(lblNombre);
            grpEstudiante.Controls.Add(txtNombre);
            grpEstudiante.Controls.Add(grpTanda);

            GroupBox grpRegistro = new GroupBox();
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Text = "Registro de asignatura";
            grpRegistro.BackColor = colorLilaClaro;
            grpRegistro.Location = new Point(15, 145);
            grpRegistro.Size = new Size(425, 320);

            Label lblAsignatura = CrearEtiqueta("Asignatura:", 20, 35);
            lblAsignatura.Name = "lblAsignatura";
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Location = new Point(105, 32);
            cmbAsignatura.Size = new Size(290, 25);
            cmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblCalificaciones = CrearEtiqueta("Calificaciones por período (0 a 100):", 20, 78);
            lblCalificaciones.Name = "lblCalificaciones";

            Label lblPeriodo1 = CrearEtiqueta("P1", 38, 108);
            Label lblPeriodo2 = CrearEtiqueta("P2", 138, 108);
            Label lblPeriodo3 = CrearEtiqueta("P3", 238, 108);
            Label lblPeriodo4 = CrearEtiqueta("P4", 338, 108);
            lblPeriodo1.Name = "lblPeriodo1";
            lblPeriodo2.Name = "lblPeriodo2";
            lblPeriodo3.Name = "lblPeriodo3";
            lblPeriodo4.Name = "lblPeriodo4";

            PrepararCaja(txtPeriodo1, "txtPeriodo1", 20, 130);
            PrepararCaja(txtPeriodo2, "txtPeriodo2", 120, 130);
            PrepararCaja(txtPeriodo3, "txtPeriodo3", 220, 130);
            PrepararCaja(txtPeriodo4, "txtPeriodo4", 320, 130);
            txtPeriodo1.Width = 80;
            txtPeriodo2.Width = 80;
            txtPeriodo3.Width = 80;
            txtPeriodo4.Width = 80;

            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Text = "Cumple con la asistencia mínima del 80 %";
            chkAsistencia.Location = new Point(20, 175);
            chkAsistencia.AutoSize = true;

            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Text = "Registrar asignatura";
            btnRegistrar.BackColor = colorBoton;
            btnRegistrar.ForeColor = colorTextoBoton;
            btnRegistrar.Location = new Point(20, 225);
            btnRegistrar.Size = new Size(375, 38);
            btnRegistrar.Click += btnRegistrar_Click;

            grpRegistro.Controls.Add(lblAsignatura);
            grpRegistro.Controls.Add(cmbAsignatura);
            grpRegistro.Controls.Add(lblCalificaciones);
            grpRegistro.Controls.Add(lblPeriodo1);
            grpRegistro.Controls.Add(lblPeriodo2);
            grpRegistro.Controls.Add(lblPeriodo3);
            grpRegistro.Controls.Add(lblPeriodo4);
            grpRegistro.Controls.Add(txtPeriodo1);
            grpRegistro.Controls.Add(txtPeriodo2);
            grpRegistro.Controls.Add(txtPeriodo3);
            grpRegistro.Controls.Add(txtPeriodo4);
            grpRegistro.Controls.Add(chkAsistencia);
            grpRegistro.Controls.Add(btnRegistrar);

            GroupBox grpLista = new GroupBox();
            grpLista.Name = "grpLista";
            grpLista.Text = "Boletín del estudiante";
            grpLista.BackColor = colorRosaClaro;
            grpLista.Location = new Point(460, 145);
            grpLista.Size = new Size(425, 320);

            lstAsignaturas.Name = "lstAsignaturas";
            lstAsignaturas.Location = new Point(20, 32);
            lstAsignaturas.Size = new Size(385, 260);
            grpLista.Controls.Add(lstAsignaturas);

            GroupBox grpResumen = new GroupBox();
            grpResumen.Name = "grpResumen";
            grpResumen.Text = "Resumen académico";
            grpResumen.BackColor = colorRosaClaro;
            grpResumen.Location = new Point(15, 480);
            grpResumen.Size = new Size(870, 125);

            lblPromedioGeneral = CrearEtiquetaResumen("Promedio general: -", 20, 30);
            lblAprobadas = CrearEtiquetaResumen("Asignaturas aprobadas: 0", 20, 60);
            lblRecuperacion = CrearEtiquetaResumen("Asignaturas en recuperación: 0", 300, 30);
            lblReprobadas = CrearEtiquetaResumen("Asignaturas reprobadas: 0", 300, 60);
            lblSituacionGeneral = CrearEtiquetaResumen("Situación general: -", 580, 30);

            btnResumen.Name = "btnResumen";
            btnResumen.Text = "Mostrar resumen";
            btnResumen.BackColor = colorBoton;
            btnResumen.ForeColor = colorTextoBoton;
            btnResumen.Location = new Point(580, 65);
            btnResumen.Size = new Size(250, 35);
            btnResumen.Click += btnResumen_Click;

            grpResumen.Controls.Add(lblPromedioGeneral);
            grpResumen.Controls.Add(lblAprobadas);
            grpResumen.Controls.Add(lblRecuperacion);
            grpResumen.Controls.Add(lblReprobadas);
            grpResumen.Controls.Add(lblSituacionGeneral);
            grpResumen.Controls.Add(btnResumen);

            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Text = "Limpiar formulario";
            btnLimpiar.BackColor = colorBoton;
            btnLimpiar.ForeColor = colorTextoBoton;
            btnLimpiar.Location = new Point(15, 625);
            btnLimpiar.Size = new Size(275, 35);
            btnLimpiar.Click += btnLimpiar_Click;

            btnSalir.Name = "btnSalir";
            btnSalir.Text = "Salir";
            btnSalir.BackColor = Color.FromArgb(190, 151, 207);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(610, 625);
            btnSalir.Size = new Size(275, 35);
            btnSalir.Click += btnSalir_Click;

            Controls.Add(grpEstudiante);
            Controls.Add(grpRegistro);
            Controls.Add(grpLista);
            Controls.Add(grpResumen);
            Controls.Add(btnLimpiar);
            Controls.Add(btnSalir);
        }

        private Label CrearEtiqueta(string texto, int posicionX, int posicionY)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Location = new Point(posicionX, posicionY);
            etiqueta.AutoSize = true;
            return etiqueta;
        }

        private void PrepararCaja(TextBox caja, string nombre, int posicionX, int posicionY)
        {
            caja.Name = nombre;
            caja.Location = new Point(posicionX, posicionY);
            caja.Width = 90;
        }

        private Label CrearEtiquetaResumen(string texto, int posicionX, int posicionY)
        {
            Label etiqueta = CrearEtiqueta(texto, posicionX, posicionY);
            etiqueta.Width = 260;
            return etiqueta;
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
