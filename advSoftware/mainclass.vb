
Imports System.Data.SqlClient
Public Class mainclass
    Dim con As New SqlConnection("Server=THINKBOOKI5\TESTINSTANCE;Database=Advsoftware;User Id=sa;Password=le-2022;")
    Sub OpenDB()
        Try
            If con.State = 0 Then
                con.Open()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Sub CloseDB()
        Try
            If con.State = 1 Then
                con.Close()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Function login(usr As String, pw As String) As String
        Try
            Dim ad As New SqlDataAdapter("SELECT   a.userName , a.userPw FROM users as a  where a.userName =@usr and a.userPw =@pw ", con)
            ad.SelectCommand.Parameters.Add("@usr", SqlDbType.VarChar, 100).Value = usr
            ad.SelectCommand.Parameters.Add("@pw", SqlDbType.VarChar, 100).Value = pw
            Dim ds As New DataSet

            OpenDB()
            ad.SelectCommand.Prepare()
            ad.Fill(ds)
            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item(0)
            Else
                Return "Error"
            End If
        Catch ex As Exception
            Return "Error"
        Finally
            CloseDB()
        End Try

    End Function

    Function createacc(usr As String, pw As String, pw2 As String) As Boolean
        Try
            ' Check if username already exists
            If IsUsernameTaken(usr) Then
                Return False ' Username already taken
            End If


            Dim cmd As New SqlCommand("insert into users values (@user,@pass)", con)
            cmd.Parameters.Add("@user", SqlDbType.VarChar, 100).Value = usr
            cmd.Parameters.Add("@pass", SqlDbType.VarChar, 100).Value = pw

            OpenDB()

            cmd.Prepare()
            If cmd.ExecuteNonQuery() > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
            Return False
        Finally
            CloseDB()

        End Try

    End Function
    Function IsUsernameTaken(username As String) As Boolean
        Try
            Dim cmd As New SqlCommand("SELECT COUNT(*) FROM users WHERE userName = @user", con)
            cmd.Parameters.AddWithValue("@user", username)
            OpenDB()
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return count > 0
        Catch ex As Exception
            Return True ' Fail-safe: block registration if something goes wrong
        Finally
            CloseDB()
        End Try
    End Function

    Sub SavePersonalData(user As String, gender As String, age As Integer, height As Decimal, weight As Decimal, goal As Decimal)
        Dim q As String = "IF EXISTS (SELECT 1 FROM UserPersonalData WHERE UserName=@u)
        UPDATE UserPersonalData SET Gender=@g, Age=@a, HeightCm=@h, CurrentWeight=@w, GoalWeight=@gw, DateUpdated=GETDATE() WHERE UserName=@u
    ELSE
        INSERT INTO UserPersonalData (UserName, Gender, Age, HeightCm, CurrentWeight, GoalWeight)
        VALUES (@u, @g, @a, @h, @w, @gw)"

        Dim cmd As New SqlCommand(q, con)
        cmd.Parameters.AddWithValue("@u", user)
        cmd.Parameters.AddWithValue("@g", gender)
        cmd.Parameters.AddWithValue("@a", age)
        cmd.Parameters.AddWithValue("@h", height)
        cmd.Parameters.AddWithValue("@w", weight)
        cmd.Parameters.AddWithValue("@gw", goal)

        OpenDB()
        cmd.ExecuteNonQuery()
        CloseDB()
    End Sub

    Sub SaveNutritionData(user As String, ferr As Decimal, zinc As Decimal, b12 As Decimal, cal As Decimal, omega As Decimal, mag As Decimal)
        Dim q As String = "IF EXISTS (SELECT 1 FROM UserNutritionData WHERE UserName=@u)
        UPDATE UserNutritionData SET Ferritin=@f, Zinc=@z, B12=@b, Calcium=@c, Omega3=@o, Magnesium=@m, DateUpdated=GETDATE() WHERE UserName=@u
    ELSE
        INSERT INTO UserNutritionData (UserName, Ferritin, Zinc, B12, Calcium, Omega3, Magnesium)
        VALUES (@u, @f, @z, @b, @c, @o, @m)"

        Dim cmd As New SqlCommand(q, con)
        cmd.Parameters.AddWithValue("@u", user)
        cmd.Parameters.AddWithValue("@f", ferr)
        cmd.Parameters.AddWithValue("@z", zinc)
        cmd.Parameters.AddWithValue("@b", b12)
        cmd.Parameters.AddWithValue("@c", cal)
        cmd.Parameters.AddWithValue("@o", omega)
        cmd.Parameters.AddWithValue("@m", mag)

        OpenDB()
        cmd.ExecuteNonQuery()
        CloseDB()
    End Sub


    Function GetPersonalData(user As String) As DataTable
        Dim ad As New SqlDataAdapter("SELECT * FROM UserPersonalData WHERE UserName = @usr", con)
        ad.SelectCommand.Parameters.AddWithValue("@usr", user)
        Dim dt As New DataTable
        OpenDB()
        ad.Fill(dt)
        CloseDB()
        Return dt
    End Function

    Function GetNutritionData(user As String) As DataTable
        Dim ad As New SqlDataAdapter("SELECT * FROM UserNutritionData WHERE UserName = @usr", con)
        ad.SelectCommand.Parameters.AddWithValue("@usr", user)
        Dim dt As New DataTable
        OpenDB()
        ad.Fill(dt)
        CloseDB()
        Return dt
    End Function

    Public Function GetFollowedDays(username As String) As Integer
        OpenDB()
        Dim cmd As New SqlCommand("SELECT FollowedDays FROM UserPersonalData WHERE UserName = @UserName", con)
        cmd.Parameters.AddWithValue("@UserName", username)
        Dim result = cmd.ExecuteScalar()
        Return If(IsDBNull(result), 0, Convert.ToInt32(result))
        CloseDB()
    End Function

    Public Function GetLastFollowDate(username As String) As Date
        OpenDB()
        Dim cmd As New SqlCommand("SELECT LastFollowDate FROM UserPersonalData WHERE UserName = @UserName", con)
        cmd.Parameters.AddWithValue("@UserName", username)
        Dim result = cmd.ExecuteScalar()
        Return If(IsDBNull(result), Date.MinValue, Convert.ToDateTime(result))
        CloseDB()
    End Function

    Public Sub SaveFollowProgress(username As String, days As Integer, lastDate As Date)
        OpenDB()
        Dim cmd As New SqlCommand("UPDATE UserPersonalData SET FollowedDays = @Days, LastFollowDate = @Date WHERE UserName = @UserName", con)
        cmd.Parameters.AddWithValue("@UserName", username)
        cmd.Parameters.AddWithValue("@Days", days)
        cmd.Parameters.AddWithValue("@Date", lastDate)
        cmd.ExecuteNonQuery()
        CloseDB()
    End Sub



End Class