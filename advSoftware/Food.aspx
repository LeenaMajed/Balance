<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MainPage.Master" CodeBehind="Food.aspx.vb" Inherits="advSoftware.Food" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .food-container {
            display: flex;
            flex-direction: column;
            align-items: flex-start;
        }

        .food-header {
            font-size: 40px;
            font-weight: bold;
            color: #2e7d32;
            margin-bottom: 25px;
            text-align: center;
            max-width: 1000px;
            margin: 0 auto;
            padding: 30px 20px;
        }

        .filter-container {
            margin-bottom: 20px;
        }

        .btn-filter {
            background-color: #2e7d32;
            color: white;
            padding: 10px 20px;
            font-size: 16px;
            border-radius: 8px;
            cursor: pointer;
            border: none;
        }

        .food-list {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
        }

        .food-card {
            flex: 0 0 calc(50% - 20px);
            box-sizing: border-box;
            border: 1px solid #ccc;
            padding: 20px;
            max-width: 100%;
        }

        .food-image {
            width: 100%;
            height: auto;
            max-height: 200px;
            object-fit: cover;
        }

        .food-name {
            font-size: 24px;
            font-weight: bold;
            margin-top: 10px;
        }

        .food-instructions {
            font-size: 16px;
            margin-top: 10px;
        }

        .food-nutrients {
            margin-top: 10px;
            font-size: 16px;
        }

        @media screen and (max-width: 768px) {
            .recipe-card {
                flex: 0 0 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="food-container">
        <div class="food-header">Fruits & Vegetables</div>

        <div class="filter-container">
            <label for="ddlNutrient">Filter by Nutrient:</label>
            <asp:DropDownList ID="ddlNutrient" runat="server">
                <asp:ListItem Text="Select a Nutrient" Value="" />
                <asp:ListItem Text="Omega 3" Value="Omega3" />
                <asp:ListItem Text="Ferritin" Value="Ferritin" />
                <asp:ListItem Text="Zinc" Value="Zinc" />
                <asp:ListItem Text="Magnesium" Value="Magnesium" />
                <asp:ListItem Text="Calcium" Value="Calcium" />
                <asp:ListItem Text="B12" Value="B12" />
            </asp:DropDownList>
            <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn-filter" OnClick="btnFilter_Click" />
        </div>

        <div class="food-list">
            <asp:Repeater ID="foodRepeater" runat="server">
                <ItemTemplate>
                    <div class="food-card">
                        <img src='<%# Eval("ImageUrl") %>' class="food-image" />
                        <div class="food-name"><%# Eval("FoodName") %></div>
                        <div class="food-instructions"><%# Eval("Notes") %></div>
                        <div class="food-nutrients">
                            <strong>Nutrients:</strong><br />
                            Omega 3: <%# Eval("Omega3") %><br /><%-- to extracts values from the data source bind to the repeater--%>
                            Ferritin: <%# Eval("Ferritin") %><br />
                            Zinc: <%# Eval("Zinc") %><br />
                            Magnesium: <%# Eval("Magnesium") %><br />
                            Calcium: <%# Eval("Calcium") %><br />
                            B12: <%# Eval("B12") %><br />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
