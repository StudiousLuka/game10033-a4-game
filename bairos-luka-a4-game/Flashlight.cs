using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Flashlight
    {
        // Flashlight position variables
        public float x;
        public float y;
        public float radius = 70;

        public void Update()
        {
            // Draw flashlight circle
            Draw.SetLineSize(0);
            Draw.SetFillColor(255, 0);
            Draw.Circle(x, y, radius);
        }

    }
}
