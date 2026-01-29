using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DBapplication
{
    public partial class RecipeView : Form
    {
        Form f;
        int id;
        private DataTable recipes;
        private int currentIndex;
        private int recipeId;
        userController controllerObj;
        public RecipeView(Form f, int id, int recipeId)
        {
            this.id = id;
            this.f = f;
            this.recipeId = recipeId;
            controllerObj = new userController();
            InitializeComponent();
            LoadRecipes();
            ShowRecipe(recipeId);

            DataTable dt = controllerObj.Selecttype();
            DataView dv = new DataView(dt);
            dv.RowFilter = "MessageType <> 'reply'";
            comtypeCB.DataSource = dv;
            comtypeCB.DisplayMember = "MessageType";
            comtypeCB.ValueMember = "MessageType";
            currentIndex = recipeId;

        }

        private void RecipeView_Load(object sender, EventArgs e)
        {

        }
        private void LoadRecipes()
        {
            recipes = controllerObj.ShowAllRecipes();
        }

        private void ShowRecipe(int index)
        {
            if (recipes != null && recipes.Rows.Count > 0)
            {
                currentIndex = index;
                if (currentIndex >= recipes.Rows.Count) currentIndex = 0;
                if (currentIndex < 0) currentIndex = recipes.Rows.Count - 1;
                DataRow recipe = recipes.Rows[currentIndex];
                NameLabel.Text = recipe["Name"].ToString();
                Descriptionlabel.Text = recipe["Description"].ToString();
                stepslabel.Text = recipe["Steps"].ToString();
                DlvlLabel.Text = recipe["Difficulty_Level"].ToString();
                labelNutritionalInfo.Text = recipe["NutritionalInfo"].ToString();
                labelCookingTime.Text = recipe["Cooking_Time"].ToString();

                int recipeID = Convert.ToInt32(recipe["RecipeID"]);
                DataTable authorInfo = controllerObj.GetRecipeAuthor(recipeID);
                if (authorInfo.Rows.Count > 0)
                {
                    dispauthor.Text = "Recipe by: " + authorInfo.Rows[0]["Author"].ToString();
                }
                if (recipe["ChefID"] != DBNull.Value || recipe["NutritionistID"] != DBNull.Value)
                {
                    followbtn.Visible = true;
                }
                else
                {
                    followbtn.Visible = false;
                }

                bool isLiked = controllerObj.IsRecipeLikedByUser(this.id, recipeID);
                pictureBoxLike.Image = isLiked ? Properties.Resources.Heart2 : Properties.Resources.Heart1;

            }

        }

        private void RecipeView_FormClosed(object sender, FormClosedEventArgs e)
        {
            f.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowRecipe(currentIndex + 1);
            checkBox1.Checked = false;
            TriedCheck.Checked = false;
            cookcheck.Checked = false;
            favcheck.Checked = false;
            checkBox3.Checked = false;
            RatingTB.Clear();
            textBox1.Clear();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowRecipe(currentIndex - 1);
            checkBox1.Checked = false;
            TriedCheck.Checked = false;
            cookcheck.Checked = false;
            favcheck.Checked = false;
            checkBox3.Checked = false;
            RatingTB.Clear();
            textBox1.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                if (double.TryParse(RatingTB.Text, out double rating))
                {
                    if (rating >= 0 && rating <= 5)
                    {
                        int Rid = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
                        int result = controllerObj.InserRating(id, Rid, rating);
                        if (result == 1)
                        {
                            MessageBox.Show("Rating was done successfully");
                            checkBox1.Checked = false;
                        }
                        else
                        {
                            result = controllerObj.updateRating(id, Rid, rating);
                            if (result == 1)
                            {
                                MessageBox.Show("You already had a rating for this recipe but it was updated to the new rating :) ");
                                checkBox1.Checked = false;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error: Rating should be between 0 and 5.");
                        checkBox1.Checked = false;
                    }

                }
                else
                {
                    MessageBox.Show("Error: Please enter a valid rating.");
                    checkBox1.Checked = false;
                }
            }

        }

        private void NameLabel_Click(object sender, EventArgs e)
        {

        }

        private void TriedCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (TriedCheck.Checked)
            {
                int Rid = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
                if (controllerObj.isRecipeInTriedList(id, Rid))
                {
                    MessageBox.Show("This recipe already exists in your tried list.");
                }
                else
                {
                    string type = "Tried List";
                    int result = controllerObj.insertTried(type, id, Rid);
                    if (result == 1)
                    { MessageBox.Show("Added to tried list successfully."); }
                }
            }
        }

        private void favcheck_CheckedChanged(object sender, EventArgs e)
        {
            if (favcheck.Checked)
            {
                int Rid = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
                if (controllerObj.isRecipeInfav(id, Rid))
                {
                    MessageBox.Show("This recipe already exists in your favorite list.");
                }
                else
                {
                    string type = "Favorite List";
                    int result = controllerObj.insertfav(type, id, Rid);
                    if (result == 1)
                    { MessageBox.Show("Added to favorite list successfully."); }
                }
            }
        }

        private void cookcheck_CheckedChanged(object sender, EventArgs e)
        {
            if (cookcheck.Checked)
            {
                int Rid = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
                if (controllerObj.isRecipeInTocook(id, Rid))
                {
                    MessageBox.Show("This recipe already exists in your To-Cook list.");
                }
                else
                {
                    string type = "To-Cook List";
                    int result = controllerObj.insertTocook(type, id, Rid);
                    if (result == 1)
                    { MessageBox.Show("Added to To-Cook list successfully."); }
                }
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                if (comtypeCB.SelectedIndex == -1)
                {
                    MessageBox.Show("Must choose a message type first.");
                    checkBox2.Checked = false;
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Can't add an empty message. Try again.");
                    checkBox2.Checked = false;
                    return;
                }
                string messageType = comtypeCB.SelectedValue.ToString();
                string content = textBox1.Text;
                int Rid = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
                int result = controllerObj.insertmessage(content, messageType, this.id, Rid);
                if (result == 1)
                {
                    MessageBox.Show(messageType + " entered successfully:)");
                }
                checkBox2.Checked = false;
            }
        }

        private void followbtn_Click(object sender, EventArgs e)
        {
            int recipeID = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
            DataRow recipe = recipes.Rows[currentIndex];
            if (recipe["ChefID"] != DBNull.Value)
            {
                int chefID = Convert.ToInt32(recipe["ChefID"]);
                if (controllerObj.isFollowingChef(id, chefID))
                {
                    MessageBox.Show("You are already following this chef.");
                }
                else
                {
                    int result = controllerObj.FollowChef(id, chefID);
                    if (result == 1)
                    { MessageBox.Show("Successfully followed the chef!"); }
                }

            }
            else if (recipe["NutritionistID"] != DBNull.Value)
            {
                int nutritionistID = Convert.ToInt32(recipe["NutritionistID"]);
                if (controllerObj.isFollowingNutritionist(id, nutritionistID))
                {
                    MessageBox.Show("You are already following this nutritionist.");
                }
                else
                {
                    int result = controllerObj.FollowNutritionist(id, nutritionistID);
                    if (result == 1) { MessageBox.Show("Successfully followed the nutritionist!"); }
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                int Rid = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
                if (controllerObj.isRecipeInshopping(id, Rid))
                {
                    MessageBox.Show("This recipe already exists in your Shopping list.");
                }
                else
                {
                    string type = "Shopping List";
                    int result = controllerObj.AddToShoppingList(type, id, Rid);
                    if (result == 1)
                    { MessageBox.Show("Added to shopping list successfully."); }
                }
            }
        }

        private void pictureBoxLike_Click(object sender, EventArgs e)
        {
            int recipeID = Convert.ToInt32(recipes.Rows[currentIndex]["RecipeID"]);
            bool isLiked = controllerObj.IsRecipeLikedByUser(this.id, recipeID);
            if (isLiked)
            {
                int result = controllerObj.UnlikeRecipe(this.id, recipeID);
                if (result == 1)
                {
                    pictureBoxLike.Image = Properties.Resources.Heart1;
                    MessageBox.Show("Recipe unliked.");
                }
            }
            else
            {
                int result = controllerObj.LikeRecipe(this.id, recipeID);
                if (result == 1)
                {
                    pictureBoxLike.Image = Properties.Resources.Heart2;
                    MessageBox.Show("Recipe liked.");
                }
            }
        }

        private void comtypeCB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dispauthor_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void labelCookingTime_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void labelNutritionalInfo_Click(object sender, EventArgs e)
        {

        }

        private void DlvlLabel_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void stepslabel_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Descriptionlabel_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
