using CLASENUEVA;
using Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Formularios
{
    public partial class FrmLista : Form
    {
        DataAlumno datos;
        List<Alumno> listaFrm;
        public FrmLista()   //constructor vacio para poder usarlo en el caso de leer desde xml
        {
            InitializeComponent();
        }
        public FrmLista(List<Alumno> lista, DataAlumno datos) : this() 
        {
            listaFrm = lista;
            this.datos = datos;
            actualizarListBox();
        }

        private void actualizarListBox()  
        {
            this.listBox1.Items.Clear();
            foreach (Alumno a in listaFrm)  //listafrm es la lista de alumnos que se pasa por parametro al formulario, y a es cada alumno de esa lista
            {
                this.listBox1.Items.Add(a.ToString());
            }
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //borramos con el indice del listbox, que es el mismo que el de la lista de alumnos, porque se agregan en el mismo orden
            int indice = listBox1.SelectedIndex; 

            if (indice != -1)
            {
                Alumno alumnoEliminar = listaFrm[indice]; 

                if (MessageBox.Show("Quiere eliminar??", "Eliminar", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    int cantidad = datos.EliminarAlumno(alumnoEliminar.Legajo);
                    //WHERE legajo = @legajo 
                    if (cantidad > 0)
                    {
                        listaFrm.RemoveAt(indice);
                        actualizarListBox();

                        MessageBox.Show("Alumno eliminado");
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un alumno");
            }
        }
        private void FrmLista_Load(object sender, EventArgs e)
        {

        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            int indice = listBox1.SelectedIndex;

            if (indice != -1) //aca lo que esta pasando es que si el indice es distinto de -1,
                              //quiere decir que hay un alumno seleccionado en el listbox,
                              
                              //entonces se puede modificar.
                              //Si no hay ninguno seleccionado, el indice va a ser -1 y no se puede modificar.
            {
                Alumno alumnomodificar = listaFrm[indice];

                FrmAlumno fAlumno = new FrmAlumno(alumnomodificar); 

                if (fAlumno.ShowDialog() == DialogResult.OK)
                {
                    int cantidad = datos.ModificarAlumno(fAlumno.AlumnoFormulario); 

                    if (cantidad > 0)
                    {
                        listaFrm[indice] = fAlumno.AlumnoFormulario;
                        actualizarListBox();

                        MessageBox.Show("Alumno modificado");
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un alumno");
            }
        }


        //constructor para xml leer

        public FrmLista(List<Alumno> lista) : this()
        {
            listaFrm = lista;
            actualizarListBox();

            btnEliminar.Enabled = false;
            btnmodificar.Enabled = false;
        }


        private void FrmLista_Load_1(object sender, EventArgs e)
        {

        }
    }
}
