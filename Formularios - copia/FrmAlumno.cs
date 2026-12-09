using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clases;
namespace Formularios
{
    public partial class FrmAlumno : Form
    {
        Alumno alumnoFormulario;
        
        private bool apellidoValido = true; 
        private bool notaValida = true;
        public FrmAlumno()
        {
            InitializeComponent();
            txtLegajo.Enabled = false; //porque se genera automaticamente en la base de datos
        }
        public FrmAlumno(Alumno unAlumno)   //modificar alumno que viene de alumnoformulario (pasado x parametro)
        {
            InitializeComponent();

            alumnoFormulario = unAlumno;
            txtLegajo.Text = alumnoFormulario.Legajo.ToString();
            txtLegajo.Enabled = false;

            txtApellido.Text = alumnoFormulario.Apellido;
            txtNombre.Text = alumnoFormulario.Nombre;
            txtNota.Text = alumnoFormulario.Nota.ToString();
        }
        public Alumno AlumnoFormulario  //para form1 para poder acceder a los datos del alumno que se cargaron en el formulario
        {
            get
            {
                return alumnoFormulario;
            }
        }
        private bool ValidarCampos() //esto es un metodo que valida los campos y devuelve true si todos son validos, sino false
        {
            nombreValido = true;
            apellidoValido = true;
            notaValida = true;

            txtNombre_Validating(txtNombre, null);
            txtApellido_Validating(txtApellido, null);
            txtNota_Validating(txtNota, null);

            return nombreValido && apellidoValido && notaValida;
        }
        private void btnAceptar_Click(object sender, EventArgs e) 
        {
            if (!ValidarCampos())  
            {
                return;
            }

            string nombre = txtNombre.Text;  // obtengo los datos de los textbox
            string apellido = txtApellido.Text;
            float nota = float.Parse(txtNota.Text);

            if (alumnoFormulario == null)  //alumnoformulario es null si es un nuevo alumno, sino es un alumno que ya existe y se esta modificando
            {
                alumnoFormulario = new Alumno(0, nombre, apellido, nota);
            }
            else
            {
                alumnoFormulario.Apellido = apellido;
                alumnoFormulario.Nombre = nombre; //modifico los datos del alumno que ya existe
                alumnoFormulario.Nota = nota;
            }

            this.DialogResult = DialogResult.OK;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; 

        }

        private void txtNota_TextChanged(object sender, EventArgs e)
        {

        }













        //VALIDACON DE DATOS ERRORPROVIDER

        private bool nombreValido = true;

        private void txtNombre_Validating(object sender, CancelEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (nombre == "")
            {
                errorProvider1.SetError(txtNombre, "no puede estar vacío");
                nombreValido = false;
            }
            else if (nombre.Length > 50)
            {
                errorProvider1.SetError(txtNombre, " no puede superar los 50 caracteres");
                nombreValido = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$"))
            {
                errorProvider1.SetError(txtNombre, "formatoinvalido");
                nombreValido = false;
            }
            else
            {
                errorProvider1.SetError(txtNombre, "");
                nombreValido = true;
            }

            //perdi el regex original
        }


        private void txtNombre_Validated(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtNombre, "");
        }





        private void txtApellido_Validating(object sender, CancelEventArgs e)
        {
            string apellido = txtApellido.Text.Trim();

            if (apellido == "")
            {
                errorProvider1.SetError(txtApellido, "no puede estar vacío");
                apellidoValido = false;
            }
            else if (apellido.Length > 50)
            {
                errorProvider1.SetError(txtApellido, "no puede superar los 50 caracteres");
                apellidoValido = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(apellido, @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$"))
            {
                errorProvider1.SetError(txtApellido, "formato invalido");
                apellidoValido = false;
            }
            else
            {
                errorProvider1.SetError(txtApellido, "");
                apellidoValido = true;
            }
        }



        private void txtApellido_Validated(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtApellido, "");  //limpia el error cuando se valida correctamente
        }



        private void txtNota_Validating(object sender, CancelEventArgs e)
        {
            float nota;

            if (txtNota.Text.Trim() == "")
            {
                errorProvider1.SetError(txtNota, "esta vacio");
                notaValida = false;
            }
            else if (!float.TryParse(txtNota.Text, out nota))
            {
                errorProvider1.SetError(txtNota, "numero invalido");
                notaValida = false;
            }
            else if (nota < 1 || nota > 10)
            {
                errorProvider1.SetError(txtNota, " debe estar entre 1 y 10");
                notaValida = false;
            }
            else
            {
                errorProvider1.SetError(txtNota, "");
                notaValida = true;
            }
        }

        private void txtNota_Validated(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtNota, ""); 
        }











        private void FrmAlumno_Load(object sender, EventArgs e)
        {

        }
    }
}
