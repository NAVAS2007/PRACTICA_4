<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="FIGURA20_18_20253469.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <!-- DataSource para Tabla CATEGOTIAS -->
        <asp:SqlDataSource ID="sdsDropDownListCategory" runat="server"
            ConnectionString="<%$ ConnectionStrings:sportsplay %>"
            ProviderName="MySql.Data.MySqlClient"
            SelectCommand="SELECT CategoryID, Category FROM Category ORDER BY Category;">
        </asp:SqlDataSource>

        <!--DataSource para Tabla PRODUCTOS con filtro -->
        <asp:SqlDataSource ID="sdsListBoxProduct" runat="server"
            ConnectionString="<%$ ConnectionStrings:sportsplay %>"
            ProviderName="MySql.Data.MySqlClient"
            SelectCommand="SELECT ProductID, Product FROM Product WHERE CategoryID = @CategoryID ORDER BY Product;">

            <SelectParameters>
                <asp:ControlParameter 
                    ControlID="ddlCategory"
                    Name="CategoryID"
                    PropertyName="SelectedValue"
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>

        <br />

        <!-- DropDownList de Categorias -->
        <asp:Label runat="server" Text="Category" /><br />
        <asp:DropDownList runat="server" ID="ddlCategory"
            AutoPostBack="true"
            DataSourceID="sdsDropDownListCategory"
            DataTextField="Category"
            DataValueField="CategoryID">
        </asp:DropDownList>

        <br /><br />

        <!--ListBox de Peoductos -->
        <asp:Label runat="server" Text="Product" /><br />
        <asp:ListBox runat="server" ID="libProduct"
            DataSourceID="sdsListBoxProduct"
            DataTextField="Product"
            DataValueField="ProductID"
            Rows="7" />

    </form>
</body>
</html>
