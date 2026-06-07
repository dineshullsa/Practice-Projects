<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LoginWeb.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="top:50%;left:50%;">
            <div>
                <asp:Label ID="lblusername" runat="server" Text="UserName"></asp:Label>
                <asp:TextBox ID="txtusername" runat="server"></asp:TextBox>
            </div>
            <div>
                <asp:Label ID="lblpassword" runat="server" Text="Password"></asp:Label>
                <asp:TextBox ID="txtpassword" runat="server"></asp:TextBox>
            </div>
            <div>
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            </div>
        </div>
        
    </form>
</body>
</html>
