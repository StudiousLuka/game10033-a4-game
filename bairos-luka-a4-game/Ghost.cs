using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MohawkGame2D
{
	public class Ghost
	{
		// Variables
		// Sprite
		Texture2D sprite;

        public Ghost()
		{
            sprite = Graphics.LoadTexture("../../../../assets/graphics/ghost.png");
        }

		// Position
		float[] x = new float[100];
		float[] y = new float[100];

		// Spawn timing
		float timer = 0;
		float interval = 1;
		int counter = 0;

		// Translates the counter integeer so Game.cs can use it
        public int Counter
		{
			get { return counter; }
		}

		// Reset the counter and timer to 0 when game over becomes true in Game.cs
		public void Reset()
		{
			counter = 0;
			timer = 0;
		}

		public void Update(float lightX, float lightY) // Variables in here get information from ghost.Update in Game.cs
        {
			// Increase timer every second
			timer += Time.DeltaTime;

			// Check if timer is equal to interval, then resets it
			if (timer >= interval && counter < 100)
			{
				timer = 0;

				// Pick a random position whenever the timer resets
				x[counter] = Random.Integer(20, 780);
				y[counter] = Random.Integer(20, 580);

				// Increase counter to count how many have spawned
				counter++;
			}

			// Check for mouse click
			if (Input.IsMouseButtonPressed(MouseButton.Left))
			{
				// Check every single ghost
				for (int i = 0; i < counter; i++)
				{
					// Calculate the distance between the flashlight and a ghost
					float ghostX = lightX - x[i];
                    float ghostY = lightY - y[i];

					// Check if the flashlight is colliding with a ghost
					if (ghostX * ghostX + ghostY * ghostY <= 80 * 80)
					{

						// Remove the clicked ghost and decrease the counter to free up indexes
						for (int j = i; j < counter - 1; j++)
						{
							x[j] = x[j + 1];
							y[j] = y[j + 1];
                        }
						counter--;
						i--;
					}
                }
			}

            // Draw ghost at the picked position
			Draw.SetLineSize(0);
			Draw.SetFillColor(255);
			for (int i = 0; i < counter; i++)
			{
				Graphics.Draw(sprite, x[i] - sprite.Width / 2, y[i] - sprite.Height / 2);
			}

        }
    }
}
