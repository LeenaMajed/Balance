Imports System.Collections.Generic

Public Class FoodInfo
    Public Property FoodName As String
    Public Property ImageUrl As String
    Public Property Omega3 As String
    Public Property Ferritin As String
    Public Property Zinc As String
    Public Property Magnesium As String
    Public Property Calcium As String
    Public Property B12 As String
    Public Property Notes As String
End Class

Public Class Food
    Inherits System.Web.UI.Page

    Private foodsList As New List(Of FoodInfo) From {
        New FoodInfo With {
            .FoodName = "Spinach",
            .ImageUrl = "Resources/spinach.jpg",
            .Omega3 = "370mg",
            .Ferritin = "2.7mg",
            .Zinc = "0.5mg",
            .Magnesium = "79mg",
            .Calcium = "99mg",
            .B12 = "0mcg",
            .Notes = "Rich in iron and magnesium. Great for salads and smoothies."
        },
        New FoodInfo With {
            .FoodName = "Avocado",
            .ImageUrl = "Resources/avocados.jpg",
            .Omega3 = "110mg",
            .Ferritin = "0.3mg",
            .Zinc = "0.6mg",
            .Magnesium = "29mg",
            .Calcium = "12mg",
            .B12 = "0mcg",
            .Notes = "High in healthy fats and Omega-3s."
        },
        New FoodInfo With {
            .FoodName = "Broccoli",
            .ImageUrl = "Resources/Broccoli.jpg",
            .Omega3 = "210mg",
            .Ferritin = "1mg",
            .Zinc = "0.4mg",
            .Magnesium = "21mg",
            .Calcium = "47mg",
            .B12 = "0mcg",
            .Notes = "Excellent source of Omega-3 from plant-based ALA."
        },
        New FoodInfo With {
            .FoodName = "Banana",
            .ImageUrl = "Resources/banana.jpg",
            .Omega3 = "32mg",
            .Ferritin = "0.3mg",
            .Zinc = "0.2mg",
            .Magnesium = "27mg",
            .Calcium = "5mg",
            .B12 = "0mcg",
            .Notes = "Popular for potassium but also has magnesium."
        },
        New FoodInfo With {
            .FoodName = "Kale",
            .ImageUrl = "Resources/Kale.jpg",
            .Omega3 = "180mg",
            .Ferritin = "1.5mg",
            .Zinc = "0.3mg",
            .Magnesium = "47mg",
            .Calcium = "150mg",
            .B12 = "0mcg",
            .Notes = "A nutrient powerhouse, especially for calcium and iron."
        },
        New FoodInfo With {
            .FoodName = "Chickpeas",
            .ImageUrl = "Resources/Chickpeas.jpeg",
            .Omega3 = "70mg",
            .Ferritin = "2.9mg",
            .Zinc = "1.3mg",
            .Magnesium = "48mg",
            .Calcium = "49mg",
            .B12 = "0mcg",
            .Notes = "A solid plant-based source of iron and zinc."
        },
        New FoodInfo With {
            .FoodName = "Almonds",
            .ImageUrl = "Resources/Almonds.jpg",
            .Omega3 = "0mg",
            .Ferritin = "1.1mg",
            .Zinc = "1.0mg",
            .Magnesium = "76mg",
            .Calcium = "76mg",
            .B12 = "0mcg",
            .Notes = "Excellent for magnesium and calcium."
        },
        New FoodInfo With {
            .FoodName = "Blueberries",
            .ImageUrl = "Resources/Blueberries.jpeg",
            .Omega3 = "58mg",
            .Ferritin = "0.3mg",
            .Zinc = "0.2mg",
            .Magnesium = "6mg",
            .Calcium = "9mg",
            .B12 = "0mcg",
            .Notes = "Low in nutrients but high in antioxidants."
        },
        New FoodInfo With {
    .FoodName = "Oranges",
    .ImageUrl = "Resources/Oranges.jpg",
    .Omega3 = "87mg",
    .Ferritin = "0.1mg",
    .Zinc = "0.1mg",
    .Magnesium = "13mg",
    .Calcium = "40mg",
    .B12 = "0mcg",
    .Notes = "Excellent source of Vitamin C, moderate in calcium."
 },
New FoodInfo With {
    .FoodName = "Sweet Potato",
    .ImageUrl = "Resources/Sweet Potato.JPG",
    .Omega3 = "70mg",
    .Ferritin = "0.7mg",
    .Zinc = "0.3mg",
    .Magnesium = "25mg",
    .Calcium = "30mg",
    .B12 = "0mcg",
    .Notes = "Good source of fiber and magnesium."
},
New FoodInfo With {
    .FoodName = "Pumpkin Seeds",
    .ImageUrl = "Resources/Pumpkin Seeds.jpg",
    .Omega3 = "100mg",
    .Ferritin = "3.3mg",
    .Zinc = "7.6mg",
    .Magnesium = "168mg",
    .Calcium = "46mg",
    .B12 = "0mcg",
    .Notes = "Rich in zinc and magnesium; excellent snack option."
},
New FoodInfo With {
    .FoodName = "Raspberries",
    .ImageUrl = "Resources/Raspberries.jpg",
    .Omega3 = "135mg",
    .Ferritin = "0.7mg",
    .Zinc = "0.5mg",
    .Magnesium = "22mg",
    .Calcium = "25mg",
    .B12 = "0mcg",
    .Notes = "Good source of Omega-3 (ALA) for a berry."
},
New FoodInfo With {
    .FoodName = "Peas",
    .ImageUrl = "Resources/Peas.jpg",
    .Omega3 = "38mg",
    .Ferritin = "1.5mg",
    .Zinc = "1.2mg",
    .Magnesium = "33mg",
    .Calcium = "25mg",
    .B12 = "0mcg",
    .Notes = "Plant-based protein with decent zinc and iron."
},
New FoodInfo With {
    .FoodName = "Figs",
    .ImageUrl = "Resources/Figs.jpg",
    .Omega3 = "17mg",
    .Ferritin = "0.4mg",
    .Zinc = "0.3mg",
    .Magnesium = "17mg",
    .Calcium = "35mg",
    .B12 = "0mcg",
    .Notes = "Naturally sweet and good for bone health."
},
New FoodInfo With {
    .FoodName = "Beetroot",
    .ImageUrl = "Resources/Beetroot.jpg",
    .Omega3 = "29mg",
    .Ferritin = "0.8mg",
    .Zinc = "0.4mg",
    .Magnesium = "23mg",
    .Calcium = "16mg",
    .B12 = "0mcg",
    .Notes = "Supports blood flow and has moderate iron."
},
New FoodInfo With {
    .FoodName = "Kiwi",
    .ImageUrl = "Resources/kiwi.jpeg",
    .Omega3 = "37mg",
    .Ferritin = "0.3mg",
    .Zinc = "0.1mg",
    .Magnesium = "17mg",
    .Calcium = "34mg",
    .B12 = "0mcg",
    .Notes = "High in Vitamin C and fiber; mild in minerals."
},
New FoodInfo With {
    .FoodName = "Carrots",
    .ImageUrl = "Resources/Carrots.jpg",
    .Omega3 = "34mg",
    .Ferritin = "0.6mg",
    .Zinc = "0.3mg",
    .Magnesium = "12mg",
    .Calcium = "33mg",
    .B12 = "0mcg",
    .Notes = "Beta-carotene rich; small amounts of minerals."
},
New FoodInfo With {
    .FoodName = "Strawberries",
    .ImageUrl = "Resources/Strawberries.jpg",
    .Omega3 = "100mg",
    .Ferritin = "0.4mg",
    .Zinc = "0.2mg",
    .Magnesium = "13mg",
    .Calcium = "16mg",
    .B12 = "0mcg",
    .Notes = "Rich in antioxidants and a good Omega-3 source for fruit."
},
New FoodInfo With {
    .FoodName = "Fortified Soy Milk",
    .ImageUrl = "Resources/Fortified Soy Milk.jpg",
    .Omega3 = "350mg",
    .Ferritin = "0.7mg",
    .Zinc = "0.6mg",
    .Magnesium = "24mg",
    .Calcium = "300mg",
    .B12 = "2.5mcg",
    .Notes = "Often enriched with B12 and calcium; great milk alternative."
},
New FoodInfo With {
    .FoodName = "Tempeh (with B12-enriched cultures)",
    .ImageUrl = "Resources/Tempeh.jpg",
    .Omega3 = "380mg",
    .Ferritin = "2.7mg",
    .Zinc = "1.3mg",
    .Magnesium = "81mg",
    .Calcium = "111mg",
    .B12 = "0.1mcg",
    .Notes = "Fermented soy product; some B12 if grown with the right bacteria."
},
New FoodInfo With {
    .FoodName = "Fortified Almond Milk",
    .ImageUrl = "Resources/Fortified Almond Milk.jpg",
    .Omega3 = "40mg",
    .Ferritin = "0.1mg",
    .Zinc = "0.3mg",
    .Magnesium = "17mg",
    .Calcium = "450mg",
    .B12 = "1.5mcg",
    .Notes = "Popular dairy alternative; check label for B12 fortification."
},
New FoodInfo With {
    .FoodName = "Shiitake Mushrooms (Dried)",
    .ImageUrl = "Resources/Shiitake Mushrooms.jpeg",
    .Omega3 = "45mg",
    .Ferritin = "1.7mg",
    .Zinc = "1.0mg",
    .Magnesium = "34mg",
    .Calcium = "2mg",
    .B12 = "1.0mcg",
    .Notes = "Contain small amounts of B12 when sun-dried."
}
  }

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindFoods()
            If Session("UserName") IsNot Nothing Then
                Dim usr As String = Session("UserName").ToString()
            Else
                Response.Redirect("login.aspx")
            End If
        End If
    End Sub

    Private Sub BindFoods(Optional nutrient As String = "")
        Dim filteredFoods As List(Of FoodInfo) = foodsList

        If Not String.IsNullOrEmpty(nutrient) Then
            filteredFoods = foodsList.Where(Function(f)
                                                Dim nutrientValue As String = f.GetType().GetProperty(nutrient).GetValue(f, Nothing).ToString()
                                                Return Not String.IsNullOrEmpty(nutrientValue) AndAlso nutrientValue <> "0mg" AndAlso nutrientValue <> "0mcg"
                                            End Function).ToList()
        End If

        foodRepeater.DataSource = filteredFoods
        foodRepeater.DataBind()
    End Sub

    Protected Sub btnFilter_Click(sender As Object, e As EventArgs)
        Dim selectedNutrient As String = ddlNutrient.SelectedValue
        BindFoods(selectedNutrient)
    End Sub
End Class
