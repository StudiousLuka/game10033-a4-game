using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        // Classes
        Darkness darkness = new Darkness();
        Flashlight flashlight = new Flashlight();
        Ghost ghost = new Ghost();

        public void Setup()
        {
            Window.SetSize(800, 600);
        }

        public void Update()
        {
            Window.ClearBackground(Color.Blue);

            // Flashlight controller
            flashlight.x = Input.GetMouseX();
            flashlight.y = Input.GetMouseY();

            ghost.Update(flashlight.x, flashlight.y);

            darkness.Update(flashlight.x, flashlight.y, flashlight.radius); // Tells variables in Darkness.cs what to do
            
            flashlight.Update();
            
        }
    }

}
