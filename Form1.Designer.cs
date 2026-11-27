using System.Drawing;
using System.Windows.Forms;

namespace Vittini_Narelin_BoletinCalificaciones
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpEstudiante;
        private GroupBox grpTanda;
        private GroupBox grpRegistro;
        private GroupBox grpLista;
        private GroupBox grpResumen;
        private Label lblNombre;
        private Label lblAsignatura;
        private Label lblCalificaciones;
        private Label lblPeriodo1;
        private Label lblPeriodo2;
        private Label lblPeriodo3;
        private Label lblPeriodo4;
        private TextBox txtNombre;
        private RadioButton rdbMatutina;
        private RadioButton rdbVespertina;
        private RadioButton rdbNocturna;
        private ComboBox cmbAsignatura;
        private TextBox txtPeriodo1;
        private TextBox txtPeriodo2;
        private TextBox txtPeriodo3;
        private TextBox txtPeriodo4;
        private CheckBox chkAsistencia;
        private Button btnRegistrar;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
        private ListBox lstAsignaturas;
        private Label lblPromedioGeneral;
        private Label lblAprobadas;
        private Label lblRecuperacion;
        private Label lblReprobadas;
        private Label lblSituacionGeneral;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpEstudiante = new GroupBox();
            grpTanda = new GroupBox();
            grpRegistro = new GroupBox();
            grpLista = new GroupBox();
            grpResumen = new GroupBox();
            lblNombre = new Label();
            lblAsignatura = new Label();
            lblCalificaciones = new Label();
            lblPeriodo1 = new Label();
            lblPeriodo2 = new Label();
            lblPeriodo3 = new Label();
            lblPeriodo4 = new Label();
            txtNombre = new TextBox();
            rdbMatutina = new RadioButton();
            rdbVespertina = new RadioButton();
            rdbNocturna = new RadioButton();
            cmbAsignatura = new ComboBox();
            txtPeriodo1 = new TextBox();
            txtPeriodo2 = new TextBox();
            txtPeriodo3 = new TextBox();
            txtPeriodo4 = new TextBox();
            chkAsistencia = new CheckBox();
            btnRegistrar = new Button();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            lstAsignaturas = new ListBox();
            lblPromedioGeneral = new Label();
            lblAprobadas = new Label();
            lblRecuperacion = new Label();
            lblReprobadas = new Label();
            lblSituacionGeneral = new Label();

            grpEstudiante.SuspendLayout();
            grpTanda.SuspendLayout();
            grpRegistro.SuspendLayout();
            grpLista.SuspendLayout();
            grpResumen.SuspendLayout();
            SuspendLayout();

            Font = new Font("Times New Roman", 10F, FontStyle.Italic);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 700);
            MinimumSize = new Size(900, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Boletín de Calificaciones";
            BackColor = Color.FromArgb(255, 246, 250);

            grpEstudiante.Name = "grpEstudiante";
            grpEstudiante.Text = "Datos del estudiante";
            grpEstudiante.BackColor = Color.FromArgb(238, 226, 248);
            grpEstudiante.Location = new Point(15, 15);
            grpEstudiante.Size = new Size(870, 115);

            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 32);

            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(95, 29);
            txtNombre.Size = new Size(365, 25);

            grpTanda.Name = "grpTanda";
            grpTanda.Text = "Tanda";
            grpTanda.BackColor = Color.FromArgb(238, 226, 248);
            grpTanda.Location = new Point(485, 20);
            grpTanda.Size = new Size(350, 65);

            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Text = "Matutina";
            rdbMatutina.AutoSize = true;
            rdbMatutina.Location = new Point(20, 27);

            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.AutoSize = true;
            rdbVespertina.Location = new Point(130, 27);

            rdbNocturna.Name = "rdbNocturna";
            rdbNocturna.Text = "Nocturna";
            rdbNocturna.AutoSize = true;
            rdbNocturna.Location = new Point(255, 27);

            grpTanda.Controls.Add(rdbMatutina);
            grpTanda.Controls.Add(rdbVespertina);
            grpTanda.Controls.Add(rdbNocturna);
            grpEstudiante.Controls.Add(lblNombre);
            grpEstudiante.Controls.Add(txtNombre);
            grpEstudiante.Controls.Add(grpTanda);

            grpRegistro.Name = "grpRegistro";
            grpRegistro.Text = "Registro de asignatura";
            grpRegistro.BackColor = Color.FromArgb(238, 226, 248);
            grpRegistro.Location = new Point(15, 145);
            grpRegistro.Size = new Size(425, 320);

            lblAsignatura.Name = "lblAsignatura";
            lblAsignatura.Text = "Asignatura:";
            lblAsignatura.AutoSize = true;
            lblAsignatura.Location = new Point(20, 35);

            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsignatura.Location = new Point(105, 32);
            cmbAsignatura.Size = new Size(290, 25);

            lblCalificaciones.Name = "lblCalificaciones";
            lblCalificaciones.Text = "Calificaciones por período (0 a 100):";
            lblCalificaciones.AutoSize = true;
            lblCalificaciones.Location = new Point(20, 78);

            lblPeriodo1.Name = "lblPeriodo1";
            lblPeriodo1.Text = "P1";
            lblPeriodo1.AutoSize = true;
            lblPeriodo1.Location = new Point(38, 108);

            lblPeriodo2.Name = "lblPeriodo2";
            lblPeriodo2.Text = "P2";
            lblPeriodo2.AutoSize = true;
            lblPeriodo2.Location = new Point(138, 108);

            lblPeriodo3.Name = "lblPeriodo3";
            lblPeriodo3.Text = "P3";
            lblPeriodo3.AutoSize = true;
            lblPeriodo3.Location = new Point(238, 108);

            lblPeriodo4.Name = "lblPeriodo4";
            lblPeriodo4.Text = "P4";
            lblPeriodo4.AutoSize = true;
            lblPeriodo4.Location = new Point(338, 108);

            txtPeriodo1.Name = "txtPeriodo1";
            txtPeriodo1.Location = new Point(20, 130);
            txtPeriodo1.Size = new Size(80, 25);

            txtPeriodo2.Name = "txtPeriodo2";
            txtPeriodo2.Location = new Point(120, 130);
            txtPeriodo2.Size = new Size(80, 25);

            txtPeriodo3.Name = "txtPeriodo3";
            txtPeriodo3.Location = new Point(220, 130);
            txtPeriodo3.Size = new Size(80, 25);

            txtPeriodo4.Name = "txtPeriodo4";
            txtPeriodo4.Location = new Point(320, 130);
            txtPeriodo4.Size = new Size(80, 25);

            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Text = "Cumple con la asistencia mínima del 80 %";
            chkAsistencia.AutoSize = true;
            chkAsistencia.Location = new Point(20, 175);

            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Text = "Registrar asignatura";
            btnRegistrar.BackColor = Color.FromArgb(207, 177, 225);
            btnRegistrar.ForeColor = Color.FromArgb(70, 45, 80);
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

            grpLista.Name = "grpLista";
            grpLista.Text = "Boletín del estudiante";
            grpLista.BackColor = Color.FromArgb(252, 230, 240);
            grpLista.Location = new Point(460, 145);
            grpLista.Size = new Size(425, 320);

            lstAsignaturas.Name = "lstAsignaturas";
            lstAsignaturas.Location = new Point(20, 32);
            lstAsignaturas.Size = new Size(385, 260);
            grpLista.Controls.Add(lstAsignaturas);

            grpResumen.Name = "grpResumen";
            grpResumen.Text = "Resumen académico";
            grpResumen.BackColor = Color.FromArgb(252, 230, 240);
            grpResumen.Location = new Point(15, 480);
            grpResumen.Size = new Size(870, 125);

            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Text = "Promedio general: -";
            lblPromedioGeneral.AutoSize = true;
            lblPromedioGeneral.Location = new Point(20, 30);

            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Text = "Asignaturas aprobadas: 0";
            lblAprobadas.AutoSize = true;
            lblAprobadas.Location = new Point(20, 60);

            lblRecuperacion.Name = "lblRecuperacion";
            lblRecuperacion.Text = "Asignaturas en recuperación: 0";
            lblRecuperacion.AutoSize = true;
            lblRecuperacion.Location = new Point(300, 30);

            lblReprobadas.Name = "lblReprobadas";
            lblReprobadas.Text = "Asignaturas reprobadas: 0";
            lblReprobadas.AutoSize = true;
            lblReprobadas.Location = new Point(300, 60);

            lblSituacionGeneral.Name = "lblSituacionGeneral";
            lblSituacionGeneral.Text = "Situación general: -";
            lblSituacionGeneral.AutoSize = false;
            lblSituacionGeneral.Location = new Point(20, 90);
            lblSituacionGeneral.Size = new Size(540, 25);

            btnResumen.Name = "btnResumen";
            btnResumen.Text = "Mostrar resumen";
            btnResumen.BackColor = Color.FromArgb(207, 177, 225);
            btnResumen.ForeColor = Color.FromArgb(70, 45, 80);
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
            btnLimpiar.BackColor = Color.FromArgb(207, 177, 225);
            btnLimpiar.ForeColor = Color.FromArgb(70, 45, 80);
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

            grpEstudiante.ResumeLayout(false);
            grpEstudiante.PerformLayout();
            grpTanda.ResumeLayout(false);
            grpTanda.PerformLayout();
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            grpLista.ResumeLayout(false);
            grpResumen.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
