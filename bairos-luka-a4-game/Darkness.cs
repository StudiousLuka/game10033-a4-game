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
            for (int y = 0; y < 600; y += 20)
            {
                for (int x = 0; x < 800; x += 20)
                {
                    Draw.Rectangle(x, y, 20, 20);
                }
            }


        }
    }
}
