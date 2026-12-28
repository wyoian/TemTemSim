using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TTHelper
{
    public class RouteKeyPressEvent
    {
        public Keys key { get; set; }
        public DateTime downtime { get; set; }
        public DateTime? uptime { get; set; }
        public Point? mousePoint { get; set; }
    }

    public class LiteralKeyEvent
    {
        public Keys key {get;set;}
        public bool down { get; set; }
        public double ms_after { get; set; }
    }
}
