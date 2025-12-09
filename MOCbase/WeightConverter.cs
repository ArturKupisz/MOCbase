using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase
{
    public static class WeightConverter
    {
        public static double ToGrams(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new Exception("Field can't be a blank.");

            input = input.Trim().ToLower().Replace(",", ".");

            // szukanie jednostki
            string[] units = { "kg", "g", "mg", "dag", "t", "oz", "lb" };
            string unit = units.FirstOrDefault(u => input.EndsWith(u));

            double value;

            if (unit != null)
            {
                string numberPart = input.Substring(0, input.Length - unit.Length).Trim();

                if (!double.TryParse(numberPart, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                    throw new Exception("Invalid value.");

                return unit switch
                {
                    "g" => value,
                    "kg" => value * 1000.0,
                    "mg" => value / 1000.0,
                    "dag" => value * 10.0,
                    "t" => value * 1_000_000.0,
                    "oz" => value * 28.3495,
                    "lb" => value * 453.592,
                    _ => throw new Exception("Unknown unit.")
                };
            }
            else
            {
                // jak brak jednostki to są g
                if (!double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                    throw new Exception("Enter valid number.");

                return value;
            }
        }
    }
}
