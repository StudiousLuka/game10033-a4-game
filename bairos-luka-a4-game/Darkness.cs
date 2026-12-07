using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Darkness
    {
        // Collision variables
        float darkX;
        float darkY;
        float closestX;
        float closestY;
        bool colliding;

        public void Update(float lightX, float lightY, float lightRadius) // Variables in here get information from darkness.Update in Game.cs
        {
            // Draws black squares across the window
            Draw.SetLineSize(0);
            for (int y = 0; y < 600; y += 10) // y position
            {
                for (int x = 0; x < 800; x += 10) // x position
                {
                    // Collision detection
                    // Find the closest point on each square to the flashlight
                    closestX = Math.Clamp(lightX, x, x + 10);
                    closestY = Math.Clamp(lightY, y, y + 10);

                    // Calculate the distance between two points
                    darkX = lightX - closestX;
                    darkY = lightY - closestY;

                    // Checking for collision
                    colliding = (darkX * darkX + darkY * darkY) <= (lightRadius * lightRadius);

                    // Makes darkness squares transparent when the flashlight is touching
                    if (colliding)
                    {
                        Draw.SetFillColor(0, 0);
                    }
                    else
                    {
                        Draw.SetFillColor(0, 255);
                    }

                    // This makes the squares appear
                    Draw.Rectangle(x, y, 10, 10);
                }
            }


        }
    }
}
