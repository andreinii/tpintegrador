namespace PruebaConsola
{
    using CLASENUEVA;
    using Clases;

    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                DataAlumno data = new DataAlumno("localhost", "escuela");
            
            List<Alumno> lista = data.SeleccionarAlumnos();

            foreach (Alumno mialumno in lista)
                {
                    Console.WriteLine(mialumno.ToString());
                }
                





                Alumno NuevoAlumno = new Alumno
                {
                   Legajo = 0,
                   Nombre = "Juan",
                   Apellido = "Perez",
                   Nota = 6

                };

               if (data.insertarAlumno(NuevoAlumno)==1)
                {
                    Console.WriteLine("Alumno insertado correctamente.");
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
