Public Class login
    Inherits System.Web.UI.Page
    Dim obj As New mainclass
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New mainclass()
        Dim user As String = obj.login(UserName.Text, Password.Text)

        If user <> "Error" Then

            Session("UserName") = user


            FormsAuthentication.RedirectFromLoginPage(user, False)


            Response.Redirect("home.aspx")
        Else
            msg1.Visible = True
            msg1.Text = "Wrong UserName Or Password"
        End If
    End Sub




End Class