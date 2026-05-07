using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FIGURA20_20_20253469
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Establecer la variable de sesión
            
            if (!IsPostBack)
            {
                //MOSTRAR CATEGORIA 1 (CALZADO) POR DEFECTO
                Session["intCategoryID"] = 1;
            }

        }
    }
}