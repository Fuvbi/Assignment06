using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.First_Project
{
    internal class _3D_PointYComparer : IComparer<_3D_Point>
    {
        public int Compare(_3D_Point? p1, _3D_Point? p2)
        {
            if (p1 == null || p2 == null) return 0;
            return p1.Y.CompareTo(p2.Y);
        }
    }
}
