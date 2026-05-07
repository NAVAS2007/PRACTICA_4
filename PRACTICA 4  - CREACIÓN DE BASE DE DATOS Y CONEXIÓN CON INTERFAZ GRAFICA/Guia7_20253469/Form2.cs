using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Guia7_20253469
{
    public partial class Form2 : Form
    {
        private MySqlConnection conn;
        private MySqlCommand insert1;
        private string sCn;

        public Form2()
        {
            InitializeComponent();

            //USANDO LA CLASE CONEXIÓN SE CREA UUN NUEVO OBJETO DE TIPO CONEXIÓN Y LO ASIGNO A cn
            conexion cn = new conexion();

            //ACCESO A LA FUNCIÓN CONEC DE LA BASE CONEXIÓN
            cn.conec();

            //AGREGO LA VARIABLE scn A LA CADENA CONEXIÓN
            sCn = cn.cadena;

            //CREO LA CONEXIÓN PENSANDO COMO ARGUMENTAR LA CADENA
            conn = new MySqlConnection(sCn);

            //ABRO LA CONEXIÓN
            conn.Open();
        }

        private void insertar2_Click(object sender, EventArgs e)
        {
            try
            {
                //CREO LA VARIABLE QUE CONTENDRÁ LA CONSULTA sql DE INSERCIÓN
                string inserparticipante;

                inserparticipante = "INSERT INTO Participantes(Codigo,Nombres,Apellidos,Edad)";
                inserparticipante += "VALUES(@carnet,@nombre,@apellido,@edad)";
                insert1 = new MySqlCommand(inserparticipante, conn);

                insert1.Parameters.Add(new MySqlParameter("@carnet", MySqlDbType.VarChar));
                insert1.Parameters["@carnet"].Value = textcode2.Text;

                insert1.Parameters.Add(new MySqlParameter("@nombre", MySqlDbType.VarChar));
                insert1.Parameters["@nombre"].Value = textnom2.Text;

                insert1.Parameters.Add(new MySqlParameter("@apellido", MySqlDbType.VarChar));
                insert1.Parameters["@apellido"].Value = textapel2.Text;

                insert1.Parameters.Add(new MySqlParameter("@edad", MySqlDbType.Int32));
                insert1.Parameters["@edad"].Value = textedad2.Text;

                insert1.ExecuteNonQuery();
                //LIMPIAMOS LOS TEXTBOX
                textcode2.Text = "";
                textnom2.Text = "";
                textapel2.Text = "";
                textedad2.Text = "";
                MessageBox.Show("Registro agregado");
                conn.Close();
            }
            catch
            {
                MessageBox.Show("Error");
            }
        }

        private void buscar2_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1(); //INSTANCIAMOS UN OBJETO DE TIPO
            formu1.Show(); // MOSTRAMOS EL FORM1
            this.Hide(); // OCULTAMOS EL FORM2 
        }

     // -----------------------------------------------MANTENIMIENTO DE REGISTROS---------------------------------------------------- //

        private void btnInsertar3_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "INSERT INTO alumno (CodigoAlumno, PrimerNombre, SegundoNombre, " +
                    "PrimerApellido, SegundoApellido, Edad, Direccion) " + "VALUES(@cod, @nom1, @nom2, @ape1, @ape2, @edad, @dir)";

                insert1 = new MySqlCommand(sql, conn);

                insert1.Parameters.AddWithValue("@cod", txtCodigo.Text);

                insert1.Parameters.AddWithValue("@nom1", txtNombre1.Text);

                insert1.Parameters.AddWithValue("@nom2", txtNombre2.Text);

                insert1.Parameters.AddWithValue("@ape1", txtApellido1.Text);

                insert1.Parameters.AddWithValue("@ape2", txtApellido2.Text);

                insert1.Parameters.AddWithValue("@edad", txtEdad3.Text);

                insert1.Parameters.AddWithValue("@dir", txtDireccion.Text);

                insert1.ExecuteNonQuery();
                MessageBox.Show("Alumno Registrado Correctamente.");
            }

            catch (Exception ex)

            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "DELETE FROM alumno WHERE CodigoAlumno = @cod";
                MySqlCommand eliminar = new MySqlCommand(sql, conn);
                eliminar.Parameters.AddWithValue("@cod", txtCodigo.Text);

                int resultado = eliminar.ExecuteNonQuery();

                if (resultado > 0)

                    MessageBox.Show("Registro Eliminado con éxito.");
                else
                    MessageBox.Show("No se encontro el alumno.");
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBuscar3_Click(object sender, EventArgs e)
        {
            try
            {
                // USO DE VARIABLE 'SELECCION'.     
                string seleccion = "SELECT * FROM alumno WHERE CodigoAlumno = '" + txtCodigo.Text + "'";
                MySqlCommand cmd = new MySqlCommand(seleccion, conn);

                MySqlDataReader dr1 = cmd.ExecuteReader();

                if (dr1.Read())
                {
                    txtNombre1.Text = dr1["PrimerNombre"].ToString();
                    txtNombre2.Text = dr1["SegundoNommbre"].ToString();
                    txtApellido1.Text = dr1["PrimerApellido"].ToString();
                    txtApellido2.Text = dr1["SegundoApellido"].ToString();
                    txtEdad3.Text = dr1["Edad"].ToString();
                    txtDireccion.Text = dr1["Dirección"].ToString();

                    MessageBox.Show("Datos Encontrados");
                }
                else
                {
                    MessageBox.Show("No se encontró el alumno");
                }
                dr1.Close(); // CERRAR EL READER
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);

            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "UPDATE alumno SET PrimerNombre= @nom1, SegundoNombre=@nom2, PrimerApellido=@ape1, " +
                    "SegundoApellido=@ape2, Edad=@edad, Direccion=@dir WHERE CodigoAlumno=@cod";

                MySqlCommand actualizar = new MySqlCommand(sql, conn);

                actualizar.Parameters.AddWithValue("@cod", txtCodigo.Text);
                actualizar.Parameters.AddWithValue("@nom1", txtNombre1.Text);
                actualizar.Parameters.AddWithValue("@nom2", txtNombre2.Text);
                actualizar.Parameters.AddWithValue("@ape1", txtApellido1.Text);
                actualizar.Parameters.AddWithValue("@ape2", txtApellido2.Text);
                actualizar.Parameters.AddWithValue("@edad", txtEdad3.Text);
                actualizar.Parameters.AddWithValue("@dir", txtDireccion.Text);

                int filas = actualizar.ExecuteNonQuery();

                if (filas > 0)

                    MessageBox.Show("Registro actualizado correctamente");
                else
                    MessageBox.Show("No se pudo actualizar el registro");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }
    }
}

        
