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

        // Score variables
        int score = 0;
        float scoreTimer = 0;

        // Game Over bool
        bool gameOver = false;

        public void Setup()
        {
            Window.SetSize(800, 600);
        }

        public void Update()
        {
            Window.ClearBackground(Color.Blue);

            // Game over condition
            if (ghost.Counter >= 10)
            {
                gameOver = true;
            }

            // If the game is not over, run the game
            if (!gameOver)
            {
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

            // If the game is over, show the game over screen
            else
            {
                // Game over text
                Text.Size = 50;
                Text.Color = Color.Red;
                Text.Draw("GAME OVER", 275, 230);

                // Retry button
                Draw.SetFillColor(Color.Green);
                Draw.Rectangle(325, 330, 150, 60);

                // Check if the retry button is clicked
                if (Input.IsMouseButtonPressed(MouseButton.Left))
                {
                    int mouseX = Input.GetMouseX();
                    int mouseY = Input.GetMouseY();
                    if (mouseX >= 325 && mouseX <= 475 && mouseY >= 330 && mouseY <= 390)
                    {
                        // Restart the game
                        gameOver = false;
                        score = 0;
                        scoreTimer = 0;
                        ghost.Reset();
                    }
                }
            }
        }
    }
}
