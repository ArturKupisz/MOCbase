using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase.Models
{
    public class Brick
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; } = "";
        public string Color { get; set; } = "";
        public double Weight { get; set; }
        public string? PicturePath { get; set; }
        public int Quantity { get; set; }
        public string Category { get; set; } = "";
    }
}
