using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Work15._10._25.FolderforModel
{
    public partial class MotorbikeTile : UserControl
    {

        public MotorbikeTile()
        {
            InitializeComponent();
        }

        public void Fill(Table_Motorbike motorbike)
        {
            if (motorbike == null) return;

            try
            {

                labelIDData.Text = motorbike.ID.ToString();
                labelModelData.Text = motorbike.Model;      
                labelBrandData.Text = motorbike.Brand;
                labelPriceData.Text = motorbike.Price.ToString("N0") + " ₽";
                labelHorsepowerData.Text = motorbike.HorsePower.ToString() + " л.с.";  
                labelMileageData.Text = motorbike.Mileage.ToString("N0") + " км";  

                string imagePath = Path.Combine(Application.StartupPath, "Pictures", motorbike.ImageName);
                if (File.Exists(imagePath))
                {
                    pictureBox1.Image = Image.FromFile(imagePath);
                }
                else
                {
                
                    pictureBox1.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void MotorbikeTile_Load(object sender, EventArgs e)
        {
    
        }

        private void labelPriceData_Click(object sender, EventArgs e)
        {
            
        }

        private void labelMileageData_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
          
        }


    }
}
