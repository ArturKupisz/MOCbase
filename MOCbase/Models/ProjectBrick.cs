using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase.Models
{
    public class ProjectBrick
    {
        public int ProjectBrick_id { get; set; }
        public int Project_id { get; set; }
        public int Brick_id { get; set; }
        public int Quantity { get; set; }
        public int AssignedQty { get; set; }
        public string SerialNumber { get; set; } = "";
        public string Color { get; set; } = "";
        public double Weight { get; set; }
        public string PicturePath { get; set; } = "";
    }
}
