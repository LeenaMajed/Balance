'Imports Microsoft.VisualStudio.TestTools.UnitTesting
'Imports advSoftware


'<TestClass>
'Public Class MainClassTests

'    <TestMethod>
'    Public Sub TestLogin_ValidUser_ReturnsUsername()
'        ' Arrange
'        Dim main As New mainclass()
'        Dim username As String = "testuser"
'        Dim password As String = "password"

'        ' Act
'        Dim result As String = main.login(username, password)

'        ' Assert - using full namespace to avoid ambiguous reference
'        Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(username, result)
'    End Sub

'    <TestMethod>
'    Public Sub TestLogin_InvalidUser_ReturnsError()
'        ' Arrange
'        Dim main As New mainclass()
'        Dim username As String = "invaliduser"
'        Dim password As String = "wrongpassword"

'        ' Act
'        Dim result As String = main.login(username, password)

'        ' Assert
'        Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual("Error", result)
'    End Sub

'End Class

Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports advSoftware ' Replace with the correct namespace
Imports System.Data

<TestClass()>
Public Class MainClassTest

    Dim mc As New mainclass()


    <TestMethod()>
    Public Sub TestLogin_Failure()
        Dim result = mc.login("wronguser", "wrongpassword")
        Assert.AreEqual("Error", result)
    End Sub

    <TestMethod()>
    Public Sub TestCreateAccount_AlreadyExists()
        Dim result = mc.createacc("testuser", "1234", "1234")
        Assert.IsFalse(result) ' testuser already exists
    End Sub

    <TestMethod()>
    Public Sub TestSavePersonalData()
        mc.SavePersonalData("testuser", "Female", 25, 160D, 60D, 55D)
        Dim dt As DataTable = mc.GetPersonalData("testuser")
        Assert.AreEqual(1, dt.Rows.Count)
        Assert.AreEqual(25, dt.Rows(0)("Age"))
    End Sub

    <TestMethod()>
    Public Sub TestSaveNutritionData()
        mc.SaveNutritionData("testuser", 30.5D, 12.3D, 450D, 900D, 1.1D, 300D)
        Dim dt As DataTable = mc.GetNutritionData("testuser")
        Assert.AreEqual(1, dt.Rows.Count)
        Assert.AreEqual(30.5D, dt.Rows(0)("Ferritin"))
    End Sub



End Class
