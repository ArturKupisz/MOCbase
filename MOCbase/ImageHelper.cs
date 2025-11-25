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
                string full = path;

                if (!File.Exists(full))
                    full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);

                if (!File.Exists(full))
                    full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", Path.GetFileName(path));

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
