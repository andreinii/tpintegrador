using CLASENUEVA;
using Clases;
using System.Collections.Generic;
using System.IO;
namespace Formularios
{
    public partial class Form1 : Form

    {
        DataAlumno datos;
        List<Alumno> listaFormulario;
        public Form1()
        {
            InitializeComponent();

            datos = new DataAlumno("localhost", "escuela");  //PARA PODER USARLO CON SQL LOCALHOST Y
        }

        private void listarToolStripMenuItem_Click(object sender, EventArgs e)
            
        {
            listaFormulario = datos.SeleccionarAlumnos(); //query 

            FrmLista frmListado = new FrmLista(listaFormulario, datos); //abre el formulario de listado y le paso la lista de alumnos y la conexion a datosalumno

            frmListado.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAlumno nuevoAlumno = new FrmAlumno();

            //show dialog es para que se abra el formulario y espere a que se cierre para continuar con la ejecucion del programa
            if (nuevoAlumno.ShowDialog() == DialogResult.OK)
            {
                int legajo = datos.insertarAlumno(nuevoAlumno.AlumnoFormulario); //esto me devuelve el legajo del alumno que se acaba de insertar en la base de datos q genera sql
                //public int insertarAlumno(Alumno alumno) 
                MessageBox.Show("Alumno agregado. Legajo: " + legajo);
            }
            else
            {
                MessageBox.Show("Accion cancelada");
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //instanciar la clase serializadora
            serializadora serializadora = new serializadora();

            //direccion del archivo xml
            string path = @"C:\Users\crist\Desktop\putavida\alumnos.xml";

           //creo la carpeta si no existw
            Directory.CreateDirectory(@"C:\Users\crist\Desktop\putavida");

            serializadora.EscribirXML(listaFormulario, path);

            MessageBox.Show("archivo XML guardado correctamente");
        }

        private void recuperarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            serializadora serializadora = new serializadora();

            string path = @"C:\Users\crist\Desktop\putavida\alumnos.xml";
            //aca lo que hago es que si el archivo existe, se lee y se muestra en un nuevo formulario de listado
            if (File.Exists(path))
            {
                List<Alumno> lista = serializadora.LeerXML(path);

                FrmLista frmListado = new FrmLista(lista);

                frmListado.Show();
            }
            else
            {
                MessageBox.Show("No se encontro el archivo XML");
            }
        }
    }
}
