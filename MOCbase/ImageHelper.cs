using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase
{
    public static class ImageHelper
    {
        public static Image? LoadImageFromPath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;

            try
            {
                // Spróbuj ścieżkę bezwzględną (jeśli plik w folderze app -> BaseDirectory)
                string full = path;
                if (!File.Exists(full))
                {
                    // spróbuj szukać w katalogu aplikacji
                    full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
                }
                if (!File.Exists(full)) return null;

                using var fs = new FileStream(full, FileMode.Open, FileAccess.Read);
                return Image.FromStream(fs);
            }
            catch
            {
                return null;
            }
        }
    }
}
