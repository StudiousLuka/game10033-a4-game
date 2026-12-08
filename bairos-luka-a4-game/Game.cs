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

        // Score Variables
        int score = 0;
        float scoreTimer = 0;

        public void Setup()
        {
            Window.SetSize(800, 600);
        }

        public void Update()
        {
            Window.ClearBackground(Color.Blue);

            // Adds 1 point to the score every second
            scoreTimer += Time.DeltaTime;
            if (scoreTimer >= 1)
            {
                score++;
                scoreTimer -= 1;
            }

            // Flashlight controller
            flashlight.x = Input.GetMouseX();
            flashlight.y = Input.GetMouseY();

            ghost.Update(flashlight.x, flashlight.y);

            darkness.Update(flashlight.x, flashlight.y, flashlight.radius); // Tells variables in Darkness.cs what to do
            
            flashlight.Update();

            // Display score on-screen
            Text.Size = 30;
            Text.Color = Color.Yellow;
            Text.Draw("" + score, 10, 565);
        }
    }

}
