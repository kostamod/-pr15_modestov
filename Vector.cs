using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modestov15
{
    
    class Vector
    {
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double Z1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public double Z2 { get; set; }

        public Vector(double x1, double y1, double z1, double x2, double y2, double z2)
        {
            X1 = x1; Y1 = y1; Z1 = z1;
            X2 = x2; Y2 = y2; Z2 = z2;
        }

        public double VX => X2 - X1;
        public double VY => Y2 - Y1;
        public double VZ => Z2 - Z1;

        public double Length() => Math.Sqrt(VX * VX + VY * VY + VZ * VZ);

        public Vector Add(Vector other) => new Vector(0, 0, 0, VX + other.VX, VY + other.VY, VZ + other.VZ);

        public Vector Subtract(Vector other) => new Vector(0, 0, 0, VX - other.VX, VY - other.VY, VZ - other.VZ);

        public double Dot(Vector other) => VX * other.VX + VY * other.VY + VZ * other.VZ;

        public double CosAngle(Vector other)
        {
            double lenProduct = Length() * other.Length();
            return lenProduct == 0 ? 0 : Dot(other) / lenProduct;
        }

        public override string ToString() => $"Vector({VX:F2}, {VY:F2}, {VZ:F2})";
    }
}
