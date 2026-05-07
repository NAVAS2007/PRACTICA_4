using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;  // AGREGADO

namespace Guia7_20253469
{
     class conexion
    {
        
        // Parámetros para la cadena conexión
        public string servidor, usuario, clave, db;
        public string cadena;


        // Función que tendrá la cadena de conexión
        public void conec()
        {
            servidor = "localhost";
            db = "bd_20253469";
            usuario = "root";
            clave = "123456";
            cadena = "Server=" + servidor + ";Database=" + db + ";Uid=" + usuario + ";Pwd=" + clave + ";Port=3307;";
        }
    }
}
