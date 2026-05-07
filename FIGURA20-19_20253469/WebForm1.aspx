<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="FIGURA20_19_20253469.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <!-- SqlDataSource con filtro LIKE -->
        <asp:SqlDataSource ID="sdsListBoxProduct" runat="server"
            ConnectionString="<%$ ConnectionStrings:sportsplay %>"
            ProviderName="MySql.Data.MySqlClient"
            SelectCommand="SELECT ProductID, Product FROM Product WHERE Product LIKE CONCAT('%', @Product, '%') ORDER BY Product;">

            <SelectParameters>
                <asp:ControlParameter
                    ControlID="txtProduct"
                    Name="Product"
                    PropertyName="Text"
                    Type="String"
                    DefaultValue="" />
            </SelectParameters>
        </asp:SqlDataSource>

        <br />

        <!--CONTROLES-->
        <asp:Label runat="server" Text="Product" /><br />

        <asp:TextBox runat="server" ID="txtProduct" /><br /><br />

        <asp:Button runat="server" ID="btnFilter" Text="Filtrar" OnClick="btnFilter_Click" /><br /><br />

        <asp:ListBox runat="server" ID="libProduct"
            DataSourceID="sdsListBoxProduct"
            DataTextField="Product"
            DataValueField="ProductID"
            Rows="7" />
        
    </form>
</body>
</html>
