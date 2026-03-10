<%@ Page Title="Health Tracker" Language="vb" AutoEventWireup="false" MasterPageFile="~/MainPage.Master" CodeBehind="home.aspx.vb" Inherits="advSoftware.home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        html, body {
            margin: 0;
            padding: 0;
            width: 100%;
            overflow-x: hidden;
            font-family: 'Segoe UI', sans-serif;
            background-color: #f9f9f9;
            box-sizing: border-box;
        }

        *, *::before, *::after {
            box-sizing: inherit;
        }

        .tracker-container {
            max-width: 1000px;
            margin: 0 auto;
            padding: 30px 20px;
        }

        h2 {
             font-size: 40px;
            font-weight: bold;
            color: #2e7d32;
            margin-bottom: 25px;
            text-align: center;
            max-width: 1000px;
            margin: 0 auto;
            padding: 30px 20px;
            /*font-size: 32px;
            color: #2e7d32;
            margin-bottom: 25px;
            text-align: center;*/
        }

        .tracker-form {
            display: flex;
            flex-direction: column;
            gap: 20px;
            width: 100%;
        }

        .tracker-form label {
            font-size: 16px;
            font-weight: bold;
            color: #2e7d32;
        }

        .tracker-form input,
        .tracker-form select {
            padding: 12px;
            font-size: 14px;
            border: 1px solid #ccc;
            border-radius: 6px;
            width: 100%;
            max-width: 100%;
        }

        .btn-action {
            padding: 12px 20px;
            background-color: #2e7d32;
            color: white;
            border: none;
            border-radius: 8px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
            min-width: 140px;
        }

        .btn-action:hover {
            background-color: #1b5e20;
        }

        .circle {
            width: 120px;
            height: 120px;
            border-radius: 50%;
            background: lightgray;
            display: flex;
            justify-content: center;
            align-items: center;
            font-size: 22px;
            font-weight: bold;
            margin: 20px auto;
        }

        .section-title {
            font-size: 24px;
            font-weight: bold;
            color: #33691e;
            margin-top: 30px;
            margin-bottom: 10px;
        }

        .status-green { color: green; font-weight: bold; }
        .status-red { color: red; font-weight: bold; }
        .status-yellow { color: orange; font-weight: bold; }

        .centered {
            display: block;
            text-align: center;
            font-size: 18px;
        }

        .btn-group {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 20px;
            margin-top: 15px;
        }

        .auto-style1 {
            width: 100%;
        }

        .auto-style2 {
            width: 30%;
        }

        table {
            width: 100%;
            border-spacing: 15px 10px;
        }

        td {
            vertical-align: top;
        }
        .auto-style3 {
            border-style: none;
            border-color: inherit;
            border-width: medium;
            padding: 12px 20px;
            background-color: #2e7d32;
            color: white;
            border-radius: 8px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
            min-width: 140px;
            margin-left: 0px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="tracker-container">
        <h2>User Health Tracker</h2>

        <div class="tracker-form">
            <table class="auto-style1">
                <tr>
                    <td class="auto-style2"><label>Gender</label></td>
                    <td><label>Age</label></td>
                    <td><label>Height (cm)</label></td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:DropDownList ID="ddlGender" runat="server">
                            <asp:ListItem Text="Male" Value="Male" />
                            <asp:ListItem Text="Female" Value="Female" />
                        </asp:DropDownList>
                    </td>
                    <td><asp:TextBox ID="txtAge" runat="server" /></td>
                    <td><asp:TextBox ID="txtHeight" runat="server" /></td>
                </tr>
                <tr>
                    <td class="auto-style2"><label>Current Weight (kg)</label></td>
                    <td><label>Goal Weight (kg)</label></td>
                </tr>
                <tr>
                    <td class="auto-style2"><asp:TextBox ID="txtCurrentWeight" runat="server" /></td>
                    <td><asp:TextBox ID="txtGoalWeight" runat="server" /></td>
                </tr>
                <tr>
                    <td colspan="3">
                        <span style="font-weight: bold;">Weight Progress:</span><br />
                        <asp:Label ID="lblWeightProgress" runat="server" CssClass="centered" />
                    </td>
                </tr>
            </table>

            <div class="section-title">BMI</div>
            <asp:Label ID="lblBMI" runat="server" CssClass="centered" />

            <div class="section-title">Nutrition Elements</div>
            <table class="auto-style1">
                <tr>
                    <td><label>Ferritin</label></td>
                    <td><label>Zinc</label></td>
                </tr>
                <tr>
                    <td><asp:TextBox ID="txtFerritin" runat="server" /></td>
                    <td><asp:TextBox ID="txtZinc" runat="server" /></td>
                </tr>
                <tr>
                    <td><label>B12</label></td>
                    <td><label>Calcium</label></td>
                </tr>
                <tr>
                    <td><asp:TextBox ID="txtB12" runat="server" /></td>
                    <td><asp:TextBox ID="txtCalcium" runat="server" /></td>
                </tr>
                <tr>
                    <td><label>Omega 3</label></td>
                    <td><label>Magnesium</label></td>
                </tr>
                <tr>
                    <td><asp:TextBox ID="txtOmega3" runat="server" /></td>
                    <td><asp:TextBox ID="txtMagnesium" runat="server" /></td>
                </tr>
            </table>

            <asp:Label ID="lblNutritionStatus" runat="server" CssClass="centered" />

            <div class="btn-group">
                <asp:Button runat="server" Text="Save" CssClass="auto-style3" OnClick="btnSave_Click" Width="685px" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn-action" Enabled="false" Visible="False" OnClick="btnUpdate_Click" />
            </div>

            <div class="section-title">Diet Progress</div>
            <asp:Button ID="btnFollowedToday" runat="server" Text="Mark as Followed Today" CssClass="btn-action" OnClick="btnFollowedToday_Click" Width="1086px" />
            <asp:Label ID="lblFollowedDays" runat="server" CssClass="centered" />

            <div class="circle">
                <asp:Label ID="lblProgressCircle" runat="server" Text="0%" />
            </div>
        </div>
    </div>
</asp:Content>
