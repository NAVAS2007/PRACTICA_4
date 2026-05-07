using MySql.Data.MySqlClient;
using Mysqlx.Session;
namespace Guia7_20253469
{
    public partial class Form1 : Form
    {
        //DEFINO UNA VARIABLE DE TIPO CONNECTION
        private MySqlConnection conn1;

        //DEFINO UNA VARIABLE DE TIPO DataAdapter
        private MySqlDataAdapter da1;

        //DEFINO UNA VARIABLE DE TIPO DataReader
        private MySqlDataReader dr1;

        //DEFINE UNA VARIABLE QUE CONTENDRÁ LA CADENA DE CONEXIÓN
        private string sCn1;

        //INSTANCIO UNA VARIABLE OleDbConnection
        MySqlConnection cnn = new MySqlConnection();
        public Form1()
        {
            InitializeComponent();

            //LINEA DE CONEXIÓN CON EL SERVIDOR DE LA BASE DE DATOS MYSQL POR MySqlConnection
            cnn.ConnectionString =
            @"Server=localhost;Database=bd_20253469; Uid=root;Pwd=123456;";

            //OCULTAMOS EL BOTÓN MODIFICAR
            modidficar1.Visible = false;

            //CONEXIÓN POR MEDIO DE MySqlClient
            conexion cn1 = new
            conexion();
            cn1.conec();
            sCn1 = cn1.cadena;
            conn1 = new MySqlConnection(sCn1);
            conn1.Open();
        }

        private void buscar1_Click(object sender, EventArgs e)
        {
            //MOSTRAMOS LOS TEXTBO OCULTOS
            textedad1.Visible = true;
            textnom1.Visible = true;
            textapel1.Visible = true;
            modidficar1.Visible = true;

            //VARIABLE QUE TENDRÁ LA CONSULTA 
            string seleccion;
            seleccion = "SELECT *FROM Participantes WHERE Codigo= '" + textcode1.Text + "'";
            da1 = new MySqlDataAdapter(seleccion, conn1);

            MySqlParameter prm = new MySqlParameter("@Codigo", MySqlDbType.VarChar);
            prm.Value = textcode1.Text;
            da1.SelectCommand.Parameters.Add(prm); dr1 = da1.SelectCommand.ExecuteReader();
            while (dr1.Read())
            {
                textnom1.Text = dr1["Nombres"].ToString().Trim();
                textapel1.Text = dr1["Apellidos"].ToString().Trim();
                textedad1.Text = dr1["Edad"].ToString().Trim();
            }
            if (dr1 != null)
            {
                MessageBox.Show("Datos Encontrados");
                dr1.Close();
            }
        }

        private void modidficar1_Click(object sender, EventArgs e)
        {
            string actualizar;
            actualizar = "Update Participantes set ";
            actualizar += " Nombres= '" + textnom1.Text + "', apellidos= '" + textapel1.Text;
            actualizar += "', Edad=" + textedad1.Text + " WHERE codigo= '" + textcode1.Text + "'";

            MySqlCommand datos = new MySqlCommand(actualizar, cnn);
            cnn.Open();

            //MANDANDO SQL A BD
            datos.ExecuteNonQuery();
            cnn.Close();
            MessageBox.Show("REGISTRO ACTUALIZADO");
            Reset();
        }

            private void Reset()
            {
            textcode1.Text = "";
            textnom1.Text = "";
            textapel1.Text = "";
            textedad1.Text = "";
            textedad1.Visible = false;
            textnom1.Visible = false;
            textapel1.Visible = false;
            modidficar1.Visible = false;

            Form2 form2 = new Form2();

            //MOSTRAMOS EL FORM2
            form2.Show();

            //OCULTAMOS EL FORM1
            this.Hide();

            } 
        }
    }

