using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MOCbase.Models;
using MOCbase.Repositories;

namespace MOCbase
{
    public partial class FormAddNewBrick : Form
    {
        public event Action? BrickCreated;
        private string? selectedImagePath = null;

        public FormAddNewBrick()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string serial = txtSerial.Text.Trim();
            string color = txtColor.Text.Trim();
            double weight;

            if (string.IsNullOrWhiteSpace(serial))
            {
                MessageBox.Show("Podaj numer seryjny!");
                return;
            }

            if (BrickRepository.SerialExists(serial))
            {
                MessageBox.Show("Klocek o takim numerze seryjnym już istnieje!");
                return;
            }

            if (!double.TryParse(txtWeight.Text, out weight) || weight <= 0)
            {
                MessageBox.Show("Podaj poprawną wagę!");
                return;
            }

            if (MessageBox.Show("Czy na pewno chcesz utworzyć klocek?",
                "Potwierdzenie", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            // zapisujemy zdjęcie jeżeli dodaliśmy takie
            string picturePath = "";
            if (!string.IsNullOrWhiteSpace(selectedImagePath))
                picturePath = SaveImageToAppFolder(selectedImagePath, serial);

            // Tworzy się klocek
            int id = BrickRepository.AddBrick(serial, color, weight, picturePath);

            InventoryRepository.CreateInventoryEntry(id);
            CategoryRepository.AssignBrickToCustom(id);

            MessageBox.Show("Klocek utworzony!");
            BrickCreated?.Invoke();
            this.Close();
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Pliki graficzne|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                picPreview.Image = Image.FromFile(selectedImagePath);
            }
        }

        private string SaveImageToAppFolder(string sourcePath, string serial)
        {
            try
            {
                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                if (!Directory.Exists(imagesDir))
                    Directory.CreateDirectory(imagesDir);

                string extension = Path.GetExtension(sourcePath);
                string filename = $"{serial}{extension}";
                string destinationPath = Path.Combine(imagesDir, filename);

                File.Copy(sourcePath, destinationPath, true);

                return Path.Combine("Images", filename);
            }
            catch
            {
                return "";
            }
        }

        private void lblColor_Click(object sender, EventArgs e)
        {

        }
    }
}
