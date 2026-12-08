using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        // Load font
        Font eightBit = Text.LoadFont("../../../../assets/fonts/8bitoperator_jve.ttf");
        // Classes
        Darkness darkness = new Darkness();
        Flashlight flashlight = new Flashlight();
        Ghost ghost = new Ghost();

        // Score variables
        int score = 0;
        float scoreTimer = 0;

        // High score array
        int[] highScore = new int[10];

        // Game Over bool
        bool gameOver = false;

        public void Setup()
        {
            Window.SetSize(800, 600);
        }

        // Keep track of high scores
        public void AddHighScore(int newScore)
        {
            // Free up high score index when a higher score takes the place of one
            for (int i = 0; i < 10; i++)
            {
                if (newScore > highScore[i])
                {
                    for (int j = 9; j > i; j--)
                    {
                        highScore[j] = highScore[j - 1];
                    }

                    // Insert new high score
                    highScore[i] = newScore;

                    break;
                }
            }
        }

        public void Update()
        {
            // Load spooky background
            Texture2D bg = Graphics.LoadTexture("../../../../assets/graphics/bg.png");
            Vector2 position = Vector2.Zero;
            Graphics.Draw(bg, position);

            // Load spooky music
            Music bgm = Audio.LoadMusic("../../../../assets/audio/bgm.ogg");
            if (Audio.IsPlaying(bgm) == false)
            {
                Audio.Play(bgm);
            }

            if (ghost.Counter >= 1) // Game over condition
            {
                AddHighScore(score); // Saves new high score upon game over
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
                Text.Font = eightBit;
                Text.Size = 30;
                Text.Color = Color.Yellow;
                Text.Draw("" + score, 10, 565);
            }

            // If the game is over, show the game over screen
            else
            {
                // Darken background
                Draw.SetFillColor(0, 120);
                Draw.Rectangle(0, 0, 800, 600);

                // Game over text
                Text.Font = eightBit;
                Text.Size = 70;
                Text.Color = Color.Red;
                Text.Draw("GAME OVER", 275, 40);

                // High scores leaderboard
                Text.Size = 20;
                Text.Color = Color.Yellow;
                Text.Draw("HIGHSCORES", 300, 120);

                // Draws list of high scores
                for (int i = 0; i < 10; i++)
                {
                    Text.Draw((i + 1) + ". " + highScore[i], 300, 140 + (i * 30));
                }

                // Retry button
                Texture2D retry = Graphics.LoadTexture("../../../../assets/graphics/retryButton.png");
                Graphics.Draw(retry, 350, 450);

                // Check if the retry button is clicked
                if (Input.IsMouseButtonPressed(MouseButton.Left))
                {
                    int mouseX = Input.GetMouseX();
                    int mouseY = Input.GetMouseY();
                    if (mouseX >= 325 && mouseX <= 475 && mouseY >= 330 && mouseY <= 490)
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
