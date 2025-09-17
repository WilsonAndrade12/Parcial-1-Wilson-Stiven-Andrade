using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataSerializers
{
    public static class CsvSerializer
    {
        // Leer archivo CSV y devolver lista de arrays string[]
        public static List<string[]> LeerCsv(string ruta)
        {
            var lineas = File.ReadAllLines(ruta);
            var datos = new List<string[]>();

            foreach (var linea in lineas.Skip(1)) // Saltar cabecera
                datos.Add(linea.Split(','));

            return datos;
        }

        // Guardar lista de arrays string[] en archivo CSV
        public static void GuardarCsv(string ruta, List<string[]> filas)
        {
            // Cabecera estática, ajústala si tu encabezado cambia
            var lineas = new List<string>();
            lineas.Add("Nombre,Edad,Nota1,Nota2,Nota3,Genero,Actividades");
            foreach (var f in filas)
                lineas.Add(string.Join(",", f));
            File.WriteAllLines(ruta, lineas);
        }
    }
}