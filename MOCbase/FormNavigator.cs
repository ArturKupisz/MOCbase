using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase
{
    public static class FormNavigator
    {
        private static string currentFormName = "";

        public static void Open<T>(Form currentForm, bool asPopup = false) where T : Form, new()
        {
            string targetName = typeof(T).Name;

            if (currentFormName == targetName && !asPopup)
                return;

            var existingForm = Application.OpenForms.OfType<T>().FirstOrDefault();

            if (asPopup)
            {
                if (existingForm == null)
                {
                    var popup = new T();

                    popup.ShowDialog(currentForm);
                }
                else
                {
                    existingForm.BringToFront();
                }

                return;
            }

            if (existingForm != null)
            {
                currentForm.Hide();
                existingForm.Show();
                currentFormName = targetName;
            }
            else
            {
                var newForm = new T();

                currentForm.Hide();
                currentFormName = targetName;

                newForm.FormClosed += (s, e) =>
                {
                    currentForm.Show();
                    currentFormName = currentForm.GetType().Name;
                };

                newForm.Show();
            }
        }

        public static void SetCurrent(Form form)
        {
            currentFormName = form.GetType().Name;
        }
    }
}
