using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class RunDirection
    {
        public Point p1 { get; set; }
        public WindowsInput.Native.VirtualKeyCode key1 { get; set; }
        public WindowsInput.Native.VirtualKeyCode? key2 { get; set; }
        public Direction direction { get; set; }

        public enum Direction
        {
            N = 0,
            NE = 1,
            E = 2,
            SE = 3,
            S = 4,
            SW = 5,
            W = 6,
            NW = 7
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;
            if (obj.GetType() != typeof(RunDirection))
                return false;
            RunDirection comp = (RunDirection)obj;
            return comp.key1 == key1 && comp.key2 == key2;// == name;
        }
        public override int GetHashCode()
        {
            return (key1.GetHashCode() + 7) * (key2.HasValue ? key2.Value.GetHashCode() : 1);
        }
    }
}

