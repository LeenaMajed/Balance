Public Class home
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Session("StartDate") Is Nothing Then
                Session("StartDate") = DateTime.Today
            End If
            If Session("FollowedDays") Is Nothing Then
                Session("FollowedDays") = 0
            End If
            If Session("UserName") IsNot Nothing Then
                Dim usr As String = Session("UserName").ToString()
                LoadUserData(usr)
            Else
                Response.Redirect("login.aspx")
            End If

            UpdateDietProgress()
            UpdateWeightProgress()
            UpdateBMI()
            EvaluateNutritionLevels()
        End If
    End Sub

    Private Sub LoadUserData(userName As String)
        Dim mc As New mainclass()
        Dim dt1 As DataTable = mc.GetPersonalData(userName)
        Dim dt2 As DataTable = mc.GetNutritionData(userName)

        If dt1.Rows.Count > 0 Then
            ddlGender.SelectedValue = dt1(0)("Gender").ToString()
            txtAge.Text = dt1(0)("Age").ToString()
            txtHeight.Text = dt1(0)("HeightCm").ToString()
            txtCurrentWeight.Text = dt1(0)("CurrentWeight").ToString()
            txtGoalWeight.Text = dt1(0)("GoalWeight").ToString()
        End If

        If dt2.Rows.Count > 0 Then
            txtFerritin.Text = dt2(0)("Ferritin").ToString()
            txtZinc.Text = dt2(0)("Zinc").ToString()
            txtB12.Text = dt2(0)("B12").ToString()
            txtCalcium.Text = dt2(0)("Calcium").ToString()
            txtOmega3.Text = dt2(0)("Omega3").ToString()
            txtMagnesium.Text = dt2(0)("Magnesium").ToString()
        End If
        Session("FollowedDays") = mc.GetFollowedDays(userName)
        ViewState("LastFollowDate") = mc.GetLastFollowDate(userName)

    End Sub

    Public Sub btnSave_Click(sender As Object, e As EventArgs)
        lblNutritionStatus.Text = "Data Saved!"
        EvaluateNutritionLevels()
        btnUpdate.Enabled = True
        UpdateDietProgress()
        UpdateWeightProgress()
        UpdateBMI()

        If lblNutritionStatus.Text = "All nutrition levels are normal." Then
            lblNutritionStatus.CssClass = "status-green"
            lblNutritionStatus.Text &= " (Data was saved)"
        Else
            lblNutritionStatus.Text &= " (Data was saved)"
            lblNutritionStatus.CssClass = "status-red"
        End If

        Dim usr As String = Session("UserName").ToString()
        Dim mc As New mainclass()
        mc.SavePersonalData(usr, ddlGender.SelectedValue, txtAge.Text, txtHeight.Text, txtCurrentWeight.Text, txtGoalWeight.Text)
        mc.SaveNutritionData(usr, txtFerritin.Text, txtZinc.Text, txtB12.Text, txtCalcium.Text, txtOmega3.Text, txtMagnesium.Text)
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        lblNutritionStatus.Text = "Data Updated!"
        lblNutritionStatus.ForeColor = Drawing.Color.Blue
        UpdateBMI()
        UpdateWeightProgress()
        EvaluateNutritionLevels()
    End Sub

    Private Sub UpdateBMI()
        Dim weight As Double
        Dim height As Double

        If Double.TryParse(txtCurrentWeight.Text, weight) AndAlso Double.TryParse(txtHeight.Text, height) AndAlso height > 0 Then
            height = height / 100 ' convert to meters
            Dim bmi = weight / (height * height)
            Dim bmiRounded = Math.Round(bmi, 2)

            If bmi < 18.5 Then
                lblBMI.Text = "BMI: " & bmiRounded.ToString() & " (Underweight)"
                lblBMI.CssClass = "centered status-red"
            ElseIf bmi >= 18.5 AndAlso bmi <= 24.9 Then
                lblBMI.Text = "BMI: " & bmiRounded.ToString() & " (Normal)"
                lblBMI.CssClass = "centered status-green"
            Else
                lblBMI.Text = "BMI: " & bmiRounded.ToString() & " (Overweight)"
                lblBMI.CssClass = "centered status-red"
            End If
        Else
            lblBMI.Text = "BMI: Invalid input"
            lblBMI.CssClass = "centered status-red"
        End If
    End Sub

    Public Sub UpdateWeightProgress()
        Dim currentWeight As Double
        Dim goalWeight As Double

        If Double.TryParse(txtCurrentWeight.Text, currentWeight) AndAlso Double.TryParse(txtGoalWeight.Text, goalWeight) Then
            Dim weightDiff As Double = Math.Abs(goalWeight - currentWeight)
            If currentWeight <= goalWeight Then
                lblWeightProgress.Text = $"Goal Reached! Difference: {weightDiff}kg"
                lblWeightProgress.CssClass = "status-green"
            Else
                lblWeightProgress.Text = $"Still to go: {weightDiff}kg"
                lblWeightProgress.CssClass = "status-yellow"
            End If
        End If
    End Sub

    Private Sub UpdateDietProgress()
        Dim followedDays As Integer = Convert.ToInt32(Session("FollowedDays"))
        Dim startDate As Date = Convert.ToDateTime(Session("StartDate"))
        Dim totalDays As Integer = 30
        Dim progressPercent As Integer = CInt((followedDays / totalDays) * 100)

        lblFollowedDays.Text = $"Followed Days: {followedDays} / {totalDays}"
        lblProgressCircle.Text = $"{progressPercent}%"

        If progressPercent >= 80 Then
            lblFollowedDays.CssClass = "status-green"
        ElseIf progressPercent >= 50 Then
            lblFollowedDays.CssClass = "status-yellow"
        Else
            lblFollowedDays.CssClass = "status-red"
        End If
        If followedDays = 30 Then
            followedDays = 0
        End If
    End Sub

    Protected Sub btnFollowedToday_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim usr As String = Session("UserName").ToString()
        Dim mc As New mainclass()

        Dim lastFollowDate As Date = mc.GetLastFollowDate(usr)

        If lastFollowDate = Date.Today Then
            lblFollowedDays.Text = "Already marked today!"
            lblFollowedDays.CssClass = "status-yellow"
            Return
        End If

        ' Increment followed days
        Dim followedDays As Integer = mc.GetFollowedDays(usr) + 1
        mc.SaveFollowProgress(usr, followedDays, Date.Today)

        ' Update session/cache for UI
        Session("FollowedDays") = followedDays
        ViewState("LastFollowDate") = Date.Today

        UpdateDietProgress()
    End Sub



    Private Sub EvaluateNutritionLevels()
        Try
            Dim ferritin = Val(txtFerritin.Text)
            Dim zinc = Val(txtZinc.Text)
            Dim b12 = Val(txtB12.Text)
            Dim calcium = Val(txtCalcium.Text)
            Dim omega3 = Val(txtOmega3.Text)
            Dim magnesium = Val(txtMagnesium.Text)

            Dim danger = ""

            If ferritin < 15 Then danger &= "Low Ferritin, "
            If zinc < 8 Then danger &= "Low Zinc, "
            If b12 < 200 Then danger &= "Low B12, "
            If calcium < 800 Then danger &= "Low Calcium, "
            If omega3 < 1 Then danger &= "Low Omega-3, "
            If magnesium < 300 Then danger &= "Low Magnesium, "

            If danger = "" Then
                lblNutritionStatus.Text = "All nutrition levels are normal."
                lblNutritionStatus.CssClass = "status-green"
            Else
                lblNutritionStatus.Text = "Warning: " & danger.TrimEnd(",")
                lblNutritionStatus.CssClass = "status-red"
            End If
        Catch ex As Exception
            lblNutritionStatus.Text = "Error evaluating nutrition."
            lblNutritionStatus.CssClass = "status-red"
        End Try
    End Sub

End Class
