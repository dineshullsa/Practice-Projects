<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="LoginWeb.Dashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lbldashboard" runat="server" Text="welcome to new dashboard"></asp:Label>
        </div>
        <div id="divsample" runat="server" style="display:none;">
            <asp:Label ID="lblsample" runat="server" Text="Congratulations you successfully setup the application!!"></asp:Label>
        </div>
        <div>
            <asp:Button ID="btnsetup" runat="server" Text="setup" OnClick="btnsetup_Click"/>
            <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
        </div>
    </form>
</body>
</html>
