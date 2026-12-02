using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Darkness
    {
        public void Update()
        {
            Draw.SetLineSize(0);
            Draw.SetFillColor(0);
            Draw.Rectangle(0, 0, 20, 20);
        }
    }
}
