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
    public partial class FormAddBrickQuantity : Form
    {
        private readonly Brick brick;
        public event Action? QuantityUpdated;
        public FormAddBrickQuantity(int brickId)
        {
            InitializeComponent();

            brick = BrickRepository.GetBrickById(brickId);

            ThemeManager.ApplyTheme(this);

            lblMode.Text = "Podaj ilość:";
            
            UpdatePreview();
        }
        private void chkByWeight_CheckedChanged(object sender, EventArgs e)
        {
            lblMode.Text = chkByWeight.Checked ? "Podaj wagę:" : "Podaj ilość:";
            UpdatePreview();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            int qtyToAdd = 0;

            if (chkByWeight.Checked)
            {
                try
                {
                    double grams = WeightConverter.ToGrams(txtValue.Text);
                    if (grams <= 0)
                    {
                        MessageBox.Show("Waga musi być większa od 0.");
                        return;
                    }

                    qtyToAdd = (int)(grams / brick.Weight);

                    if (qtyToAdd <= 0)
                    {
                        MessageBox.Show("Podana waga jest zbyt mała.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
            }
            else
            {
                if (!int.TryParse(txtValue.Text, out qtyToAdd) || qtyToAdd <= 0)
                {
                    MessageBox.Show("Podaj poprawną ilość.");
                    return;
                }
            }

            InventoryRepository.AddQuantity(brick.Id, qtyToAdd);

            // >>>>> NOWE
            QuantityUpdated?.Invoke();

            this.Close();
        }
        private void UpdatePreview()
        {
            if (!chkByWeight.Checked)
            {
                lblPreview.Text = "";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtValue.Text))
            {
                lblPreview.Text = "";
                return;
            }

            try
            {
                // przeliczenie na gramy
                double grams = WeightConverter.ToGrams(txtValue.Text);

                if (grams <= 0)
                {
                    lblPreview.Text = "Podana waga jest niepoprawna.";
                    return;
                }

                // przeliczenie na ilość
                int qty = (int)(grams / brick.Weight);

                if (qty <= 0)
                {
                    lblPreview.Text = "Za mało, aby stworzyć 1 sztukę.";
                    return;
                }

                lblPreview.Text = $"≈ {qty} szt.";
            }
            catch
            {
                lblPreview.Text = "Nieprawidłowa wartość.";
            }
        }

        private void txtValue_TextChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }
    }
}
