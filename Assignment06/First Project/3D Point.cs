using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.First_Project
{
    internal class _3D_Point :IComparable< _3D_Point>,ICloneable
    {
        public double X { get; set; }
        public double Y { get; set; }

        public double Z { get; set; }



        public _3D_Point() { }

        public _3D_Point(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates:({X},{Y},{Z})";
        }

        public int CompareTo(_3D_Point? other)
        {
            if (this.X > other?.X)
            { return 1; }
            else if (this.X < other?.X)
            { return -1; }
            else { return 0; }


        }

        public object Clone()
        {

            return new _3D_Point()
            {

                X = this.X,
                Y = this.Y,
                Z = this.Z
            };
        }
    }
}
