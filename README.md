# FlockingProject_Celine_Cathy

In this project, we use the Monogame framework to create a simulation of the flocking behavior of birds based on Craig Reynold’s Boids program (Link: http://www.red3d.com/cwr/boids/).

A bird modifies its position and velocity based on the behavior of the neighbouring birds around it by using the following three steering behaviours:
- Alignment: Every bird aligns its velocity to match the birds near it.  
- Cohesion: Every bird moves to the average position of the bird near it.
- Avoidance: Every bird steers to avoid overlapping with neighbouring bird.

In this implementation, we added a predator bird that chases the flock of birds. Therefore, there is an extra rule to allow the birds to run away from this chasing predator.
