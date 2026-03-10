<%@ Page Title="Login" Language="vb" AutoEventWireup="false" MasterPageFile="~/logInM.Master" CodeBehind="login.aspx.vb" Inherits="advSoftware.login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" >
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Login to Your Health Portal</h2>

    <label for="UserName">Username:</label>
    <asp:TextBox ID="UserName" runat="server" />

    <label for="Password">Password:</label>
    <asp:TextBox ID="Password" runat="server" TextMode="Password" />

    <asp:Button ID="Button1" runat="server" Text="Login" CssClass="btn" />

    <asp:Label ID="msg1" runat="server" CssClass="error" />

    <a href="Register.aspx">Don't have an account? Register here</a>
</asp:Content>
