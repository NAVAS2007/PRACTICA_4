<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="FIGURA20_20_20253469.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        
        <!--SqlDataSource con SessionParameter -->
        <asp:SqlDataSource ID="sdsListBoxProduct" runat="server"
            ConnectionString="<%$ ConnectionStrings:sportsplay %>"
            ProviderName="MySql.Data.MySqlClient"
            SelectCommand="SELECT ProductID, Product FROM Product WHERE categoryID = @CategoryID ORDER BY Product;">

            <SelectParameters>
                <asp:SessionParameter 
                    Name="CategoryID"
                    SessionField="intCategoryID"
                    Type="Int32"
                    DefaultValue="1" />
            </SelectParameters>
        </asp:SqlDataSource>

        <br />

        <asp:ListBox runat="server" ID="libProduct"
            DataSourceID="sdsListBoxProduct"
            DataTextField="Product"
            DataValueField="ProductID"
            Rows="7" />
    </form>
</body>
</html>
