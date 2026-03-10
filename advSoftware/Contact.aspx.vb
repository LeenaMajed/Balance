Imports System.Net
Imports System.Net.Mail
Public Class Contact
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("UserName") IsNot Nothing Then
            Dim usr As String = Session("UserName").ToString()
        Else
            Response.Redirect("login.aspx")
        End If
    End Sub
    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If Page.IsValid Then
            Dim name As String = txtName.Text.Trim()
            Dim email As String = txtEmail.Text.Trim()
            Dim message As String = txtMessage.Text.Trim()

            Try
                ' Set up the email message
                Dim mail As New MailMessage()
                mail.From = New MailAddress(email)
                mail.To.Add("majedleena5@gmail.com")
                mail.Subject = "New Contact Message from balance"
                mail.Body = $"Name: {name}{Environment.NewLine}Email: {email}{Environment.NewLine}Message:{Environment.NewLine}{message}"

                ' SMTP Configuration
                Dim smtp As New SmtpClient("smtp.gmail.com", 587)
                smtp.Credentials = New NetworkCredential("majedleena5@gmail.com.com", "leena2leena2")

                smtp.Send(mail)

                lblStatus.ForeColor = Drawing.Color.Green
                lblStatus.Text = "Thank you! Your message has been sent successfully."

                ' Clear the form
                txtName.Text = ""
                txtEmail.Text = ""
                txtMessage.Text = ""

            Catch ex As Exception
                lblStatus.ForeColor = Drawing.Color.Red
                lblStatus.Text = "An error occurred while sending your message. Please try again later."
            End Try
        End If
    End Sub

End Class