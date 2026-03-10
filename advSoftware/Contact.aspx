<%@ Page Title="Contact Us" Language="vb" AutoEventWireup="false" MasterPageFile="~/MainPage.Master" CodeBehind="Contact.aspx.vb" Inherits="advSoftware.Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* the whole content container to center evrything*/
        .contact-container {
            display: flex;/*to center the content both vertically and horizontally*/
            justify-content: center;
            align-items: center;
            width: 100%;
            height: 100vh; /* to fill the whole screen */
            box-sizing: border-box; /* Prevent overflow */
        }

        /* Content Box that fills the screen */
        .contact-content {
            width: 100%;
            height: 100%; /* to make sure it takes full height and width of the container */
            box-sizing: border-box;
            display: flex;
            flex-direction: column;
            justify-content: center; 
        }

        h1 {
            color: #2e7d32;
            font-size: 40px; 
            text-align: center;
            font-weight: bold;
        }

        .contact-form {
            display: flex;
            flex-direction: column;
            gap: 16px;/*for spacing*/
            width: 100%;
        }

        .contact-form label {
            font-size: 22px;
            font-weight: bold;
            color: #2e7d32;
        }

        .contact-form input,
        .contact-form textarea {
           /*shared attrebutes */
            width: 100%;
            padding: 14px;
            border: 1px solid #ccc;
            border-radius: 8px;
            font-size: 14px;
        }

        .contact-form textarea {
            resize: vertical;
            height: 160px;
        }

        /* Button Styling */
        .btn-submit {
            padding: 16px;
            font-size: 20px;
            font-weight: bold;
            background-color: #2e7d32;
            color: white;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            transition: 0.3s;
        }

        .btn-submit:hover {
            background-color: #1b5e20;
        }

        /* Contact Info bello the form*/
        .info {
            margin-top: 28px;
            text-align: center;
            font-size: 18px;
            color: #33691e;
        }

        .info a {
            color: #2e7d32;
            font-size: 20px;
            font-weight: bold;
            text-decoration: none;
        }
        .form-label {
    font-size: 22px;
    font-weight: bold;
    color: #2e7d32;
}
.form-input {
    width: 100%;
    padding: 14px;
    border: 1px solid #ccc;
    border-radius: 8px;
    font-size: 14px;
    box-sizing: border-box;
}

    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="contact-container">
        <div class="contact-content">
            <h1>Contact Us</h1>
            <div class="contact-form">
    <asp:Label ID="lblName" runat="server" Text="Your Name" CssClass="form-label"></asp:Label>
    <asp:TextBox ID="txtName" runat="server" CssClass="form-input" placeholder="Enter your name"></asp:TextBox>
   

    <asp:Label ID="lblEmail" runat="server" Text="Your Email" CssClass="form-label"></asp:Label>
    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" placeholder="Enter your email" TextMode="Email"></asp:TextBox>
    

    <asp:Label ID="lblMessage" runat="server" Text="Your Message" CssClass="form-label"></asp:Label>
    <asp:TextBox ID="txtMessage" runat="server" CssClass="form-input" TextMode="MultiLine" Rows="6"
        placeholder="Enter your message"></asp:TextBox>
   
    <asp:Button ID="btnSubmit" runat="server" Text="Send Message" CssClass="btn-submit" OnClick="btnSubmit_Click" />

    <asp:Label ID="lblStatus" runat="server" ForeColor="Green" Font-Bold="true" />
</div>

            <div class="info">
                <p>Or reach us directly:</p>
                <p><i class='bx bx-phone'></i> Phone: <a href="tel:+1234567890">+1 (234) 567-890</a></p>
                <p><i class='bx bx-envelope'></i> Email: <a href="mailto:contact@balance.com">contact@balance.com</a></p>
            </div>
        </div>
    </div>
</asp:Content>
