 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.IO;

using System.Collections.Generic;
namespace Clases
{
    public class serializadora
    {

        public void EscribirXML(List<Alumno> lista, string path) {
            using (StreamWriter sw = new StreamWriter(path, false))
            {

                XmlSerializer serializador = new XmlSerializer(typeof(List<Alumno>));
                serializador.Serialize(sw, lista);

            }
        }



        //no se como hacer que esto se guarde en sql
        public List<Alumno> LeerXML(string path)
        {
            List<Alumno> lista;

            using (StreamReader sr = new StreamReader(path))
            {
                XmlSerializer serializador = new XmlSerializer(typeof(List<Alumno>));

                lista = (List<Alumno>)serializador.Deserialize(sr);
            }

            return lista;
        }






    }
}