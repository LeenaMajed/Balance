Public Class Register
    Inherits System.Web.UI.Page
    Dim obj As New mainclass
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub



    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Check for empty username or password
        If String.IsNullOrWhiteSpace(usern.Text) OrElse
           String.IsNullOrWhiteSpace(pass1.Text) OrElse
           String.IsNullOrWhiteSpace(pass2.Text) Then

            msg1.Visible = True
            msg2.Visible = False
            msg1.Text = "Username and password fields cannot be empty."
            Exit Sub
        End If

        ' Check if passwords match
        If pass1.Text = pass2.Text Then
            ' Check if username already exists
            If obj.IsUsernameTaken(usern.Text) Then
                msg1.Visible = True
                msg2.Visible = False
                msg1.Text = "Username already exists. Please choose another one."
            Else
                ' Attempt to create account
                Dim success As Boolean = obj.createacc(usern.Text, pass1.Text, pass2.Text)
                If success Then
                    msg2.Visible = True
                    msg1.Visible = False
                    msg2.Text = "Registration successful"
                Else
                    msg1.Visible = True
                    msg2.Visible = False
                    msg1.Text = "An error occurred during registration"
                End If
            End If
        Else
            msg1.Visible = True
            msg2.Visible = False
            msg1.Text = "Passwords do not match"
        End If
    End Sub


End Class