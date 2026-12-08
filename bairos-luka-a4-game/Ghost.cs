using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
	public class Ghost
	{
		// Variables
		// Position
		float[] x = new float[100];
		float[] y = new float[100];

		// Spawn Timing
		float timer = 0;
		float interval = 3;
		int counter = 0;

        public void Update()
        {
			// Increase timer
			timer += Time.DeltaTime;

			// Check if timer is equal to interval, then resets it
			if (timer >= interval && counter < 100)
			{
				timer = 0;

				// Pick a random position whenever the timer resets
				x[counter] = Random.Integer(0, 800);
				y[counter] = Random.Integer(0, 600);

				// Increase counter to count how many have spawned
				counter++;
			}
            // Draw ghost at the picked position
			Draw.SetLineSize(0);
			Draw.SetFillColor(255);
			for (int i = 0; i < counter; i++)
			{
				Draw.Circle(x[i], y[i], 20);
			}

        }
    }
}
