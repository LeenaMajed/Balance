<%@ Page Title="Contact Us" Language="vb" AutoEventWireup="false" MasterPageFile="~/MainPage.Master" CodeBehind="Contact.aspx.vb" Inherits="advSoftware.Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Full screen container */
        .contact-container {
            display: flex;
            justify-content: center;
            align-items: center;
            width: 100%;
            height: 100vh; /* Full height */
            
           
            box-sizing: border-box; /* Prevent overflow */
        }

        /* Content Box that fills the screen */
        .contact-content {
            width: 100%;
            height: 100%; /* Ensure it takes full height */
            
            box-sizing: border-box;
            display: flex;
            flex-direction: column;
            justify-content: center; /* Center content vertically */
        }

        h1 {
            color: #2e7d32;
            font-size: 40px; /* Large font size */
            
            text-align: center;
            font-weight: bold;
        }

        .contact-form {
            display: flex;
            flex-direction: column;
            gap: 16px;
            width: 100%;
        }

        .contact-form label {
            font-size: 22px;
            font-weight: bold;
            color: #2e7d32;
        }

        .contact-form input,
        .contact-form textarea {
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

        /* Contact Info */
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
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="contact-container">
        <div class="contact-content">
            <h1>Contact Us</h1>
            
            <div class="contact-form">
                <label for="name">Your Name</label>
                <input type="text" id="name" name="name" placeholder="Enter your name">

                <label for="email">Your Email</label>
                <input type="email" id="email" name="email" placeholder="Enter your email">

                <label for="message">Your Message</label>
                <textarea id="message" name="message" placeholder="Enter your message"></textarea>
                
                <asp:Button ID="btnSubmit" runat="server" Text="Send Message" CssClass="btn-submit" />
            </div>

            <div class="info">
                <p>Or reach us directly:</p>
                <p><i class='bx bx-phone'></i> Phone: <a href="tel:+1234567890">+1 (234) 567-890</a></p>
                <p><i class='bx bx-envelope'></i> Email: <a href="mailto:contact@balance.com">contact@balance.com</a></p>
            </div>
        </div>
    </div>
</asp:Content>
