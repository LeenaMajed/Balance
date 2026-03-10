<%@ Page Title="Register" Language="vb" AutoEventWireup="false" MasterPageFile="~/logInM.Master" CodeBehind="Register.aspx.vb" Inherits="advSoftware.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" >
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Create Your Account</h2>

    <label for="usern">Username:</label>
    <asp:TextBox ID="usern" runat="server" />

    <label for="pass1">Password:</label>
    <asp:TextBox ID="pass1" runat="server" TextMode="Password" />

    <label for="pass2">Confirm Password:</label>
    <asp:TextBox ID="pass2" runat="server" TextMode="Password" />

    <asp:Button ID="Button1" runat="server" Text="Register" CssClass="btn" />
    <div>
    <asp:Label ID="msg1" runat="server" CssClass="error"/>
    </div>
    <asp:Label ID="msg2" runat="server" CssClass="error" ForeColor="#33CC33" Visible="False"/>
    <a href="login.aspx">

    Already have an account? Login here</a>
</asp:Content>
