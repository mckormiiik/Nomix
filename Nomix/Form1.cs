using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Nomix
{
    public partial class Form1 : Form
    {
        
        public class Drink
        {
            public string Name { get; set; }
            public double SugarGrams { get; set; }
            public bool HasSweetener { get; set; }

            public Drink(string name, double sugarGrams, bool hasSweetener)
            {
                Name = name;
                SugarGrams = sugarGrams;
                HasSweetener = hasSweetener;
            }

            
            public override string ToString()
            {
                return Name;
            }
        }

       
        double totalSugar = 0.0;
        const double DAILY_LIMIT = 30.0; 

        
        List<Drink> database = new List<Drink>();

        public Form1()
        {
            InitializeComponent();
            SetupDatabase();

            
            panelFill.Width = 0;
            UpdateDashboard();
        }

        
        private void SetupDatabase()
        {
            database.Add(new Drink("Store Latte", 18.0, false));
            database.Add(new Drink("Fitness Water", 0.0, true)); 
            database.Add(new Drink("Cola", 39.0, false));
            database.Add(new Drink("Diet Cola", 0.0, true));
            database.Add(new Drink("Orange Juice", 21.0, false));

          
            cmbDrinks.DataSource = database;
        }

      
        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            Drink selectedDrink = (Drink)cmbDrinks.SelectedItem;

            if (selectedDrink != null)
            {
                
                totalSugar += selectedDrink.SugarGrams;

               
                string currentTime = DateTime.Now.ToString("h:mm tt");

             
                string log = $"{selectedDrink.Name} \t {currentTime} \t {selectedDrink.SugarGrams}g";

               
                if (selectedDrink.HasSweetener)
                {
                    log += " (Artificial Sweetener!)";
                }

          
                listBoxHistory.Items.Add(log);

               
                UpdateDashboard();

               
                if (totalSugar > DAILY_LIMIT)
                {
                    MessageBox.Show("Limit exceeded! WHO recommends limiting added sugars to less than 10% of total energy intake.", "Health Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

      
        private void btnReset_Click(object sender, EventArgs e)
        {
            totalSugar = 0.0;
            listBoxHistory.Items.Clear();
            UpdateDashboard();
        }

        
        private void UpdateDashboard()
        {
         
            lblCounter.Text = $"{totalSugar}g / {DAILY_LIMIT}g";

           
            int maxWidth = panelBackground.Width;


            double percentage = totalSugar / DAILY_LIMIT;

            
            if (percentage > 1.0)
            {
                percentage = 1.0;
            }

            
            panelFill.Width = (int)(maxWidth * percentage);
        }
    }
}
