<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="FIGURA20_17_20253469.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
       <form id="form1" runat="server">
        <asp:SqlDataSource 
            ID="sdsListBoxProduct" 
            runat="server"
            ConnectionString="<%$ ConnectionStrings:SportsPlay %>"
            ProviderName="MySql.Data.MySqlClient"
            SelectCommand="SELECT ProductID, Product FROM Product ORDER BY Product">
        </asp:SqlDataSource>

        <asp:Label runat="server" Text="Product" /><br />
        <asp:ListBox runat="server" ID="libProduct"
            DataSourceID="sdsListBoxProduct" 
            DataTextField="Product"
            DataValueField="ProductID" 
            Rows="7" />
    </form>
</body>
</html>
