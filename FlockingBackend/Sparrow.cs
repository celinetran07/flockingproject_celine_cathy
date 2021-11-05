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
						
						//amountToSteer = new Vector2(0,0);

         base.amountToSteer = Alignment(sparrows)+Cohesion(sparrows)+Avoidance(sparrows);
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
        private Vector2 Alignment (List<Sparrow> sparrows){
            Vector2 resultVelocity = new Vector2(0,0);
			Vector2 emptyVector = new Vector2(0,0);
            int count = 0;
            foreach(var sparrow in sparrows){
                    //Check if the squared distance is less than the squared neighbour radius
					var distanceSquared = Vector2.DistanceSquared(this.Position,sparrow.Position);
            		
                    if (distanceSquared < World.NeighbourRadius && distanceSquared !=0 && this != sparrow){   
                        //add sparrow’s velocity to the result vector.
                        resultVelocity+=sparrow.Velocity;
                        count++;
                    
                }
            }
            if(count!=0){
                // Then, calculate the average velocity.
                resultVelocity = resultVelocity / count;
				//normalize the average velocity and multiply by maxspeed
				resultVelocity = Vector2.NormalizeVector(resultVelocity) * World.MaxSpeed;
				//subtract this sparrow’s velocity from the calculated average and normalize again
				resultVelocity = resultVelocity - this.Velocity;
				resultVelocity = Vector2.NormalizeVector(resultVelocity);
				//Return the result vector.
				return resultVelocity;
            }
            else{
            	return emptyVector;
            }
        }

		///<summary>
        /// Cohesion is similar to alignment except here every sparrows adjusts its position to match the average
		/// position of the neighbouring sparrows. The algorithm is almost the same as alignment except we are 
		///calculating average position instead of velocity. All the other steps are the same. 
        ///</summary>
        private Vector2 Cohesion (List<Sparrow> sparrows){
            Vector2 resultPosition = new Vector2(0,0);
			//sum position  of all sparrows near this Sparrow.
			Vector2 emptyVector = new Vector2(0,0);
            int count =0;
            foreach(Sparrow sparrow in sparrows){
                    //Check if the squared distance is less than the squared neighbour radius
					var distanceSquared = Vector2.DistanceSquared(this.Position,sparrow.Position);
                    if (distanceSquared < World.NeighbourRadius && distanceSquared !=0 && this != sparrow){
                        resultPosition+=sparrow.Position;
                        count++;
                    }
                }
            
            if(count!=0){
                //Calculate the avg position of the sparrow near this sparrow
                resultPosition = resultPosition / count;
                /*2.Move the sparrow to the average position you just calculated*/
                resultPosition = resultPosition - this.Position;
				/*3.Normalize the result vector and multiply by MaxSpeed.*/	
				resultPosition = Vector2.NormalizeVector(resultPosition) * World.MaxSpeed;
				/*4.Now we want to get the sparrow’s velocity after displacement.*/
				resultPosition = resultPosition - this.Velocity;
                /*Normalize the final vector and return the result.*/
				resultPosition = Vector2.NormalizeVector(resultPosition);
				return resultPosition;
            }
            else{
            	return emptyVector;
            }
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
			Vector2 differencePosition = new Vector2(0,0);
			Vector2 resultVector = new Vector2(0,0);
            Vector2 emptyVector = new Vector2(0,0);
			int count = 0;
			foreach(Sparrow sparrow in sparrows){
                //Check if the squared distance is less than the squared neighbour radius
                //and the sparrow is not itself
				var distanceSquared = Vector2.DistanceSquared(this.Position,sparrow.Position);
                if (distanceSquared < World.AvoidanceRadius && distanceSquared !=0 && this != sparrow){
                    //calculate the difference between the two positions by subtracting the other sparrow’s position from this sparrow’s position.
					differencePosition = this.Position - sparrow.Position;
                    //Then divide the difference by the distance
					differencePosition = differencePosition / distanceSquared;
					//Add this difference to a result vector
                    resultVector += differencePosition;
					count++;
                    }
                }

            if(count!=0){
                //calculate the average
                resultVector = resultVector / count;
                //Repeat steps 4, 5 from Alignment 
                //Normalize the average vector and multiply by MaxSpeed.
                resultVector = Vector2.NormalizeVector(resultVector) * World.MaxSpeed;
                /*subtract this sparrow’s velocity from the calculated average and normalize again.*/
                resultVector = resultVector - this.Velocity;
                /*Normalize the final vector and return the result.*/
                resultVector = Vector2.NormalizeVector(resultVector);
                return resultVector;
            }
            else{
                return emptyVector;
            }

			
        }
			
        ///<summary>
		///This method takes as input a Raven object and 
        ///returns a Vector2 representing the amount to steer to flee the raven.
        ///</summary>
        private Vector2 FleeRaven (Raven raven){
            Vector2 differencePosition = new Vector2(0,0);
            Vector2 emptyVector = new Vector2(0,0);
            //Calculate the squared distance between this Sparrow’s position and the raven.
            var distanceSquared = Vector2.DistanceSquared(this.Position,raven.Position);
            //If the calculated squared distance is less than the squared avoidance radius, 
            if (distanceSquared < World.AvoidanceRadius && distanceSquared !=0){
                //calculate the difference between the two positions by 
                //subtracting the raven’s position from this sparrow’s position. 
                differencePosition=this.Position - raven.Position;
                //Then divide the difference by the distance.
                //Then divide the difference by the distance
				differencePosition = differencePosition / distanceSquared;
				//Normalize the difference you just calculated and multiply by Max speed.
                differencePosition = Vector2.NormalizeVector(differencePosition) * World.MaxSpeed;
                return differencePosition;
            }
            else{
                return emptyVector;
            }
        }
        
    }
}
