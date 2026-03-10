<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MainPage.Master" CodeBehind="recipes.aspx.vb" Inherits="advSoftware.recipes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
       
         
        
        .recipe-container {
            display: flex;
            flex-direction: column;
            align-items: flex-start;
             
            
        }

        .recipe-header {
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

        .recipe-list {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
        }

        .recipe-card {
            flex: 0 0 calc(50% - 20px); /* Two per row */
            box-sizing: border-box;
            border: 1px solid #ccc;
            padding: 20px;
            max-width: 100%;
        }

        .recipe-image {
            width: 100%;
            height: auto;
            max-height: 200px;
            object-fit: cover;
        }

        .recipe-name {
            font-size: 24px;
            font-weight: bold;
            margin-top: 10px;
        }

        .recipe-instructions {
            font-size: 16px;
            margin-top: 10px;
        }

        .recipe-nutrients {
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
    <div class="recipe-container">
        <div class="recipe-header">Recipes</div>

        <!-- Filter Dropdown -->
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

        <!-- Recipe List -->
        <div class="recipe-list">
            <asp:Repeater ID="recipeRepeater" runat="server">
                <ItemTemplate>
                    <div class="recipe-card">
                        <img src="<%# Eval("ImageUrl") %>" class="recipe-image" />
                        <div class="recipe-name"><%# Eval("RecipeName") %></div>
                        <div class="recipe-instructions"><%# Eval("Instructions") %></div>
                        <div class="recipe-nutrients">
                            <strong>Nutrients:</strong><br />
                            Omega 3: <%# Eval("Omega3") %><br />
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
