// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    public class Game
    {
        // Classes
        Darkness darkness = new Darkness();
        Flashlight flashlight = new Flashlight();

        public void Setup()
        {
            Window.SetSize(800, 600);
        }

        public void Update()
        {
            Window.ClearBackground(Color.Blue);
            darkness.Update();

            // Flashlight controller
            flashlight.x = Input.GetMouseX();
            flashlight.y = Input.GetMouseY();
            flashlight.Update();
            
        }
    }

}
