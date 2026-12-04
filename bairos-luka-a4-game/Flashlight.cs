using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Flashlight
    {
        // Flashlight osition variables
        public float x;
        public float y;

        public void Update()
        {
            // Draw flashlight circle
            Draw.SetLineSize(0);
            Draw.SetFillColor(255);
            Draw.Circle(x, y, 80);
        }

    }
}
