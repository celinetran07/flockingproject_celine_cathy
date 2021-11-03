using System;
using System.Collections.Generic;
using System.Linq;
namespace FlockingBackend
{
    ///<summary>
    ///This class is used to represent a single sparrow. 
    ///</summary>
    public class Sparrow: Bird
    {
        //The constructor, properties and fields as specified in the instructions document.
        public Sparrow():base()
        {
        }

        public Sparrow(int positionVx, int positionVy, int velocityVx, int velocityVy)
        :base(positionVx,positionVy,velocityVx,velocityVy)
        {

        }
       
        ///<value> Property <c>Rotation</c> to rotate the Sparrow to face the direction it is moving toward.
        ///</value>
        public override float Rotation
        {
            get 
            {
                return (float)Math.Atan2(this.Velocity.Vy, this.Velocity.Vx); 
            }
        }


        ///<summary>
        ///This method is an event handler to calculate and set amountToSteer vector using the flocking algorithm rules
        ///This method should add to amountToSteer the sum of the vectors returned by Cohesion, Avoidance and Alignment helper methods.
        ///</summary>
        ///<param name="sparrows">List of sparrows</param>
        public override void CalculateBehaviour(List<Sparrow> sparrows) 
        {
            //TODO: Set the amountToSteer vector with the vectors returned by 
            //Cohesion, Alignment, Avoidance methods

            base.amountToSteer += Alignment(sparrows);
        }

        ///<summary>
        ///This method is an event handler to calculate and set amountToSteer vector using the flocking algorithm rules
        ///This method should add to amountToSteer the sum of the vectors returned by Cohesion, Avoidance and Alignment helper methods.
        ///</summary>
        ///<param name="sparrows">List of sparrows</param>
        public void CalculateRavenAvoidance(Raven raven)
        {
            //TODO: Set the amountToSteer vector with the vectors returned by 
            //Cohesion, Alignment, Avoidance methods

       
        }

        ///<summary>
        /// The idea of alignment is for every sparrow to align its velocity to the average of the sparrows near it.
        /// This method takes as input a sparrow list and calculates for this Sparrow, how much it should adjust its
        /// velocity to align itself with the nearby sparrows.
        ///</summary>
        ///<summary>
        /// The idea of alignment is for every sparrow to align its velocity to the average of the sparrows near it.
        /// This method takes as input a sparrow list and calculates for this Sparrow, how much it should adjust its
        /// velocity to align itself with the nearby sparrows.
        ///</summary>
        private Vector2 Alignment (List<Sparrow> sparrows){
            Vector2 sumVelocity = new Vector2(0,0);
            int count = 0;
            foreach(Sparrow sparrow in sparrows){
                     //Check if the squared distance is less than the squared neighbour radius
                    if (Vector2.DistanceSquared(this.Position,sparrow.Position) < Math.Pow(World.NeighbourRadius,2)){
                        //Check if the sparrow in the list is not equal to this sparrow object (itself)
                        if(this.Position.Vx!=sparrow.Position.Vx && this.Position.Vy!=sparrow.Position.Vy){
                            //add sparrow’s velocity to the result vector.
                            sumVelocity+=sparrow.Velocity;
                            count++;
                    }
                }
            }
            if(count!=0){
            // Then, calculate the average velocity.
            Vector2 averageVelocity = sumVelocity / count;
						//normalize the average velocity and multiply by maxspeed
						averageVelocity = Vector2.NormalizeVector(averageVelocity)*World.MaxSpeed;
						//subtract this sparrow’s velocity from the calculated average and normalize again
						Vector2 alignedVelocity = averageVelocity - this.Velocity;
						alignedVelocity = Vector2.NormalizeVector(alignedVelocity);
						//Return the result vector.
						return alignedVelocity;
            }
            else{
                return sumVelocity;
            }
        }

				///<summary>
        /// Cohesion is similar to alignment except here every sparrows adjusts its position to match the average
				/// position of the neighbouring sparrows. The algorithm is almost the same as alignment except we are 
				///calculating average position instead of velocity. All the other steps are the same. 
        ///</summary>
        private Vector2 Cohesion (List<Sparrow> sparrows){
					//sum position  of all sparrows near this Sparrow.
						Vector2 sumPosition = new Vector2();
            int count =0;
            foreach(Sparrow sparrow in sparrows){
                     //Check if the squared distance is less than the squared neighbour radius
                    if (Vector2.DistanceSquared(this.Position,sparrow.Position) < World.NeighbourRadius){
                        //Check if the sparrow in the list is not equal to this sparrow object (itself)
                        if(this.Position.Vx!=sparrow.Position.Vx && this.Position.Vy!=sparrow.Position.Vy){
                            //add sparrow’s velocity to the result vector.
                            sumPosition+=sparrow.Position;
                            count++;
                    }
                }
            }
            //calculate the average position.
            Vector2 averagePosition = sumPosition / count;
						/*2.Move the sparrow to the average position you just calculated*/
						Vector2 displacementVector = averagePosition - this.Velocity;
						/*3.Normalize the result vector and multiply by MaxSpeed.*/	
						displacementVector = Vector2.NormalizeVector(displacementVector*World.MaxSpeed);
						/*4.Now we want to get the sparrow’s velocity after displacement.*/
						Vector2 vectorVelocity = displacementVector - this.Velocity;
						/*Normalize the final vector and return the result.*/
						vectorVelocity =  Vector2.NormalizeVector(displacementVector);
						return vectorVelocity;
        }


				///<summary>
				///The idea behind avoidance is slightly different compared to the other two behaviours. 
				///Here, every sparrow tries to adjust its velocity to avoid converging into the sparrows near it. To do so, the algorithm is as follows. 
				///</summary>
        private Vector2 Avoidance (List<Sparrow> sparrows){
				/*1.For each sparrow in the list of Sparrows, calculate the squared distance between this Sparrow’s position and a sparrow in the list.*/
				/*2.If the calculated squared distance is less than the squared avoidance radius (Note, the avoidance radius is different from the 
					neighbour radius) and the sparrow is not itself, calculate the difference between the two positions by subtracting the other 
					sparrow’s position from this sparrow’s position. */
					Vector2 differencePosition = new Vector2();
					Vector2 resultVector = new Vector2();
					int count = 0;
					foreach(Sparrow sparrow in sparrows){
                     //Check if the squared distance is less than the squared neighbour radius
                    if (Vector2.DistanceSquared(this.Position,sparrow.Position) < World.AvoidanceRadius){
                        //Check if the sparrow in the list is not equal to this sparrow object (itself)
                        if(this.Position.Vx!=sparrow.Position.Vx && this.Position.Vy!=sparrow.Position.Vy){
                            //calculate the difference between the two positions by subtracting the other sparrow’s position from this sparrow’s position.
														differencePosition = this.Position - sparrow.Position;
														differencePosition = differencePosition / Vector2.DistanceSquared(this.Position,sparrow.Position);
														resultVector += differencePosition;
														count++;
                    }
                }
			
            }
				/*3.Then divide the difference by the distance. The reason for this is we want to set the magnitude of the velocity
					 of this sparrow to be inversely proportional to the distance of a neighbouring sparrow. That is, if the sparrow is further away, 
					 this sparrow only needs to adjust its velocity by a small amount and the closer the neighbouring sparrow is, 
					 the more this sparrow needs to adjust its velocity. Add this difference to a result vector and calculate the average.*/

				/*4.Repeat steps 4, 5 from Alignment for the average difference vector that you just calculated and return the result.*/
        }







        //private Vector2 FleeRaven(Raven raven);
        
    }
}