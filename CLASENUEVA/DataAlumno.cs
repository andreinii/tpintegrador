using Clases;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace CLASENUEVA
{
    public class DataAlumno
    {
        string connectionString;

        public DataAlumno (string server, string database)
                    {
            connectionString = $"server={server};database={database};uid=root;pwd=;";
        }


        private MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(connectionString);
        }



        public int insertarAlumno(Alumno alumno)
        {
            int legajoGenerado = 0;

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "INSERT INTO alumnos (nombre, apellido, nota) VALUES (@nombre, @apellido, @nota)";

                MySqlCommand comando = new MySqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@nombre", alumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", alumno.Apellido);
                comando.Parameters.AddWithValue("@nota", alumno.Nota);

                comando.ExecuteNonQuery();

                legajoGenerado = (int)comando.LastInsertedId;
            }
            catch (MySqlException ex)
            {
                throw ex;
            }

            return legajoGenerado;
        }








        public int ModificarAlumno(Alumno alumno)
        {
            int cantidad = 0;

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "UPDATE alumnos SET nombre = @nombre, apellido = @apellido, nota = @nota WHERE legajo = @legajo"; //es literal igual pero con where 

                MySqlCommand comando = new MySqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@legajo", alumno.Legajo);
                comando.Parameters.AddWithValue("@nombre", alumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", alumno.Apellido);
                comando.Parameters.AddWithValue("@nota", alumno.Nota);

                cantidad = comando.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                throw;
            }

            return cantidad;
        }





        public int EliminarAlumno(int legajo)
        {
            int cantidad = 0;

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "DELETE FROM alumnos WHERE legajo = @legajo";

                MySqlCommand comando = new MySqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@legajo", legajo);

                cantidad = comando.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                throw;
            }

            return cantidad;
        }
















        public List<Alumno> SeleccionarAlumnos()
        {
            List<Alumno> listaAlumnos = new List<Alumno>();

            try
            {



                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "SELECT * FROM alumnos";
                MySqlCommand comando = new MySqlCommand(query, conexion);

                MySqlDataReader reader = comando.ExecuteReader();

                while(reader.Read())
                {
                    int legajo = reader.GetInt32("legajo");
                    string nombre = reader.GetString("nombre");
                    string apellido = reader.GetString("apellido");
                    float nota = reader.GetFloat("nota");


                    Alumno Mialumno = new Alumno(legajo, nombre, apellido, nota);
                    listaAlumnos.Add(Mialumno);
                }

            }
            catch (MySqlException ex)
            {

                throw ex;
            }



            return listaAlumnos;
        }


    }
}
