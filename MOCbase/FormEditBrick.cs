using MOCbase.Models;
using MOCbase.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOCbase
{
    public partial class FormEditBrick : Form
    {

        public event Action? BrickUpdated;

        private Brick brick;
        private string? selectedImagePath = null;

        public FormEditBrick(int brickId)
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);

            brick = BrickRepository.GetBrickById(brickId);
            LoadBrickData();
        }

        private void LoadBrickData()
        {
            txtSerial.Text = brick.SerialNumber;
            txtWeight.Text = brick.Weight.ToString();
            txtColor.Text = brick.Color;

            if (!string.IsNullOrWhiteSpace(brick.PicturePath))
                picPreview.Image = ImageHelper.LoadImageFromPath(brick.PicturePath);
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Obrazy|*.jpg;*.png;*.jpeg;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                picPreview.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string newSerial = txtSerial.Text.Trim();
            string newColor = txtColor.Text.Trim();

            if (newSerial != brick.SerialNumber && BrickRepository.SerialExists(newSerial))
            {
                MessageBox.Show("Ten numer seryjny jest już zajęty!");
                return;
            }

            if (!double.TryParse(txtWeight.Text, out double newWeight))
            {
                MessageBox.Show("Podaj poprawną wagę.");
                return;
            }

            string picturePath = brick.PicturePath;

            if (!string.IsNullOrWhiteSpace(selectedImagePath))
                picturePath = SaveImage(newSerial, selectedImagePath);

            BrickRepository.UpdateBrick(brick.Id, newSerial, newColor, newWeight, picturePath);

            MessageBox.Show("Zaktualizowano klocek!");
            BrickUpdated?.Invoke();
            Close();
        }

        private string SaveImage(string serial, string source)
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string extension = Path.GetExtension(source);
                string dest = Path.Combine(dir, $"{serial}{extension}");

                File.Copy(source, dest, true);

                return Path.Combine("Images", $"{serial}{extension}");
            }
            catch
            {
                return brick.PicturePath ?? "";
            }
        }
    }
}
