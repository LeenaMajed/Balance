Imports System.Collections.Generic

Public Class RecipeInfo
    Public Property RecipeName As String
    Public Property ImageUrl As String
    Public Property Omega3 As String
    Public Property Ferritin As String
    Public Property Zinc As String
    Public Property Magnesium As String
    Public Property Calcium As String
    Public Property B12 As String
    Public Property Instructions As String
End Class

Public Class recipes
    Inherits System.Web.UI.Page

    ' Sample list of recipes
    Private recipesList As New List(Of RecipeInfo) From {
    New RecipeInfo With {
    .RecipeName = "Grilled Salmon",
    .ImageUrl = "Resources/grilled-salmon-final-2.jpg",
    .Omega3 = "1200mg",
    .Ferritin = "5mcg",
    .Zinc = "3mg",
    .Magnesium = "60mg",
    .Calcium = "150mg",
    .B12 = "5mcg",
    .Instructions = "Marinate the salmon with lemon, olive oil, and spices. Grill for 15 minutes on each side."
},
New RecipeInfo With {
    .RecipeName = "Chicken Salad",
    .ImageUrl = "Resources/chicken-salad.jpeg",
    .Omega3 = "100mg",
    .Ferritin = "10mcg",
    .Zinc = "2mg",
    .Magnesium = "50mg",
    .Calcium = "200mg",
    .B12 = "2mcg",
    .Instructions = "Mix lettuce, grilled chicken, tomatoes, cucumbers, and a lemon vinaigrette."
},
New RecipeInfo With {
    .RecipeName = "Vegetable Stir Fry",
    .ImageUrl = "Resources/vegteablestrir.jpeg",
    .Omega3 = "50mg",
    .Ferritin = "5mcg",
    .Zinc = "4mg",
    .Magnesium = "30mg",
    .Calcium = "250mg",
    .B12 = "0mcg",
    .Instructions = "Stir fry broccoli, carrots, and peppers in olive oil with soy sauce."
},
New RecipeInfo With {
    .RecipeName = "Tofu Scramble",
    .ImageUrl = "Resources/tofu-scramble-2.jpg",
    .Omega3 = "100mg",
    .Ferritin = "3mcg",
    .Zinc = "2mg",
    .Magnesium = "80mg",
    .Calcium = "150mg",
    .B12 = "0mcg",
    .Instructions = "Crumble tofu, sauté with onions, spinach, turmeric, and pepper."
},
New RecipeInfo With {
    .RecipeName = "Spinach and Cheese Omelet",
    .ImageUrl = "Resources/spinach-cheese-omelette.jpg",
    .Omega3 = "50mg",
    .Ferritin = "4mcg",
    .Zinc = "1mg",
    .Magnesium = "70mg",
    .Calcium = "200mg",
    .B12 = "2mcg",
    .Instructions = "Beat eggs, pour into a pan, add spinach and cheese, cook until set."
},
New RecipeInfo With {
    .RecipeName = "Quinoa Salad",
    .ImageUrl = "Resources/quinoa-salad-9.jpg",
    .Omega3 = "120mg",
    .Ferritin = "3mcg",
    .Zinc = "3mg",
    .Magnesium = "90mg",
    .Calcium = "100mg",
    .B12 = "0mcg",
    .Instructions = "Cook quinoa, toss with chopped veggies, feta, and vinaigrette."
},
New RecipeInfo With {
    .RecipeName = "Lentil Soup",
    .ImageUrl = "Resources/lentil-soup.jpeg",
    .Omega3 = "200mg",
    .Ferritin = "8mcg",
    .Zinc = "4mg",
    .Magnesium = "70mg",
    .Calcium = "120mg",
    .B12 = "0mcg",
    .Instructions = "Simmer lentils with onions, garlic, carrots, and stock for 30 minutes."
},
New RecipeInfo With {
    .RecipeName = "Avocado Toast",
    .ImageUrl = "Resources/Avocado-Toast.jpg",
    .Omega3 = "200mg",
    .Ferritin = "3mcg",
    .Zinc = "2mg",
    .Magnesium = "30mg",
    .Calcium = "50mg",
    .B12 = "0mcg",
    .Instructions = "Toast bread, mash avocado with lemon, salt, and pepper, then spread over toast."
},
New RecipeInfo With {
    .RecipeName = "Roasted Chicken",
    .ImageUrl = "Resources/roast-chicken.jpg",
    .Omega3 = "300mg",
    .Ferritin = "15mcg",
    .Zinc = "5mg",
    .Magnesium = "40mg",
    .Calcium = "100mg",
    .B12 = "2mcg",
    .Instructions = "Rub chicken with olive oil and seasoning, then roast at 400°F for 1 hour."
},
New RecipeInfo With {
    .RecipeName = "Salmon Salad",
    .ImageUrl = "Resources/salmon-salad.jpg",
    .Omega3 = "1500mg",
    .Ferritin = "6mcg",
    .Zinc = "2mg",
    .Magnesium = "40mg",
    .Calcium = "120mg",
    .B12 = "6mcg",
    .Instructions = "Flake cooked salmon and mix with greens, avocado, and dressing."
},
New RecipeInfo With {
    .RecipeName = "Sweet Potato Fries",
    .ImageUrl = "Resources/swwetpotato.jpeg",
    .Omega3 = "0mg",
    .Ferritin = "10mcg",
    .Zinc = "3mg",
    .Magnesium = "60mg",
    .Calcium = "30mg",
    .B12 = "0mcg",
    .Instructions = "Cut sweet potatoes into strips, season, and bake at 400°F for 30 minutes."
},
New RecipeInfo With {
    .RecipeName = "Chickpea Curry",
    .ImageUrl = "Resources/chickpea-curry.jpg",
    .Omega3 = "100mg",
    .Ferritin = "5mcg",
    .Zinc = "4mg",
    .Magnesium = "70mg",
    .Calcium = "180mg",
    .B12 = "0mcg",
    .Instructions = "Simmer chickpeas with coconut milk, tomatoes, and curry spices."
},
New RecipeInfo With {
    .RecipeName = "Cauliflower Rice",
    .ImageUrl = "Resources/cauliflower-rice.jpg",
    .Omega3 = "0mg",
    .Ferritin = "2mcg",
    .Zinc = "2mg",
    .Magnesium = "20mg",
    .Calcium = "40mg",
    .B12 = "0mcg",
    .Instructions = "Grate cauliflower and sauté in olive oil until soft."
},
New RecipeInfo With {
    .RecipeName = "Eggplant Parmesan",
    .ImageUrl = "Resources/eggplant parmesan.jpeg",
    .Omega3 = "200mg",
    .Ferritin = "3mcg",
    .Zinc = "4mg",
    .Magnesium = "60mg",
    .Calcium = "250mg",
    .B12 = "0mcg",
    .Instructions = "Bread and bake eggplant slices, then layer with marinara and cheese."
},
New RecipeInfo With {
    .RecipeName = "Beef Stew",
    .ImageUrl = "Resources/beef-stew.jpg",
    .Omega3 = "300mg",
    .Ferritin = "20mcg",
    .Zinc = "6mg",
    .Magnesium = "50mg",
    .Calcium = "120mg",
    .B12 = "4mcg",
    .Instructions = "Cook beef, onions, carrots, and potatoes in broth for 2 hours."
},
New RecipeInfo With {
    .RecipeName = "Mango Smoothie",
    .ImageUrl = "Resources/mango-smoothie.jpg",
    .Omega3 = "100mg",
    .Ferritin = "2mcg",
    .Zinc = "1mg",
    .Magnesium = "30mg",
    .Calcium = "60mg",
    .B12 = "0mcg",
    .Instructions = "Blend mango, yogurt, and ice until smooth."
},
New RecipeInfo With {
    .RecipeName = "Greek Yogurt Parfait",
    .ImageUrl = "Resources/Greek-Yogurt.jpg",
    .Omega3 = "50mg",
    .Ferritin = "4mcg",
    .Zinc = "2mg",
    .Magnesium = "40mg",
    .Calcium = "200mg",
    .B12 = "2mcg",
    .Instructions = "Layer Greek yogurt with granola and mixed berries."
},
New RecipeInfo With {
    .RecipeName = "Pasta Primavera",
    .ImageUrl = "Resources/PastaPrimavera.jpg",
    .Omega3 = "30mg",
    .Ferritin = "3mcg",
    .Zinc = "2mg",
    .Magnesium = "50mg",
    .Calcium = "100mg",
    .B12 = "0mcg",
    .Instructions = "Toss cooked pasta with sautéed veggies and olive oil."
},
New RecipeInfo With {
    .RecipeName = "Chicken Stir Fry",
    .ImageUrl = "Resources/chicken-stir-fry.jpg",
    .Omega3 = "200mg",
    .Ferritin = "10mcg",
    .Zinc = "3mg",
    .Magnesium = "60mg",
    .Calcium = "100mg",
    .B12 = "2mcg",
    .Instructions = "Stir fry chicken with broccoli, carrots, and soy sauce."
},
New RecipeInfo With {
    .RecipeName = "Shrimp Tacos",
    .ImageUrl = "Resources/shrimp_tacos-1.jpg",
    .Omega3 = "600mg",
    .Ferritin = "4mcg",
    .Zinc = "5mg",
    .Magnesium = "50mg",
    .Calcium = "150mg",
    .B12 = "6mcg",
    .Instructions = "Grill shrimp, then serve on soft tortillas with slaw."
},
New RecipeInfo With {
    .RecipeName = "Stuffed Bell Peppers",
    .ImageUrl = "Resources/Stuffed Peppers.jpg",
    .Omega3 = "150mg",
    .Ferritin = "10mcg",
    .Zinc = "3mg",
    .Magnesium = "40mg",
    .Calcium = "200mg",
    .B12 = "2mcg",
    .Instructions = "Stuff bell peppers with rice, beans, and spices, then bake."
},
New RecipeInfo With {
    .RecipeName = "Cabbage Stir Fry",
    .ImageUrl = "Resources/cabbage-stir-fry-recipe.jpg",
    .Omega3 = "50mg",
    .Ferritin = "5mcg",
    .Zinc = "2mg",
    .Magnesium = "60mg",
    .Calcium = "180mg",
    .B12 = "0mcg",
    .Instructions = "Stir fry cabbage with garlic, soy sauce, and sesame oil."
}
    }

    ' When the page loads, bind data to the repeater
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindRecipes()
            If Session("UserName") IsNot Nothing Then
                Dim usr As String = Session("UserName").ToString()
            Else
                Response.Redirect("login.aspx")
            End If
        End If
    End Sub

    ' Bind the recipes to the repeater
    Private Sub BindRecipes(Optional nutrient As String = "")
        Dim filteredRecipes As List(Of RecipeInfo) = recipesList

        ' If a nutrient filter is selected, filter the recipes
        If Not String.IsNullOrEmpty(nutrient) Then
            filteredRecipes = recipesList.Where(Function(r)
                                                    Dim nutrientValue As String = r.GetType().GetProperty(nutrient).GetValue(r, Nothing).ToString()
                                                    ' Exclude recipes with a "0" value for the selected nutrient
                                                    Return Not String.IsNullOrEmpty(nutrientValue) AndAlso nutrientValue <> "0mcg" AndAlso nutrientValue <> "0mg"
                                                End Function).ToList()
        End If

        ' Bind the filtered list to the repeater
        recipeRepeater.DataSource = filteredRecipes
        recipeRepeater.DataBind()
    End Sub

    ' Filter the recipes when the button is clicked
    Protected Sub btnFilter_Click(sender As Object, e As EventArgs)
        Dim selectedNutrient As String = ddlNutrient.SelectedValue
        BindRecipes(selectedNutrient)
    End Sub
End Class
