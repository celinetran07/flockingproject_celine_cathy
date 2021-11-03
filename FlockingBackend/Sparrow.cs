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

            //base.amountToSteer += Alignment(sparrows);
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
            Vector2 sumVelocity = new Vector2();
            int count =0;
            foreach(var sparrow in sparrows){
                     //Check if the squared distance is less than the squared neighbour radius
                    if (Vector2.DistanceSquared(this.Position,sparrow.Position) < World.NeighbourRadius){
                        //Check if the sparrow in the list is not equal to this sparrow object (itself)
                        if(this.Position.Vx!=sparrow.Position.Vx && this.Position.Vy!=sparrow.Position.Vy){
                            //add sparrow’s velocity to the result vector.
                            sumVelocity+=sparrow.Velocity;
                            count++;
                    }
                }
            }
            // Then, calculate the average velocity.
            Vector2 averageVelocity = sumVelocity / count;
						//normalize the average velocity
						averageVelocity = Vector2.NormalizeVector(averageVelocity)*World.MaxSpeed;
						Vector2 alignedVelocity = averageVelocity-this.Velocity;
						return alignedVelocity;
        }
        
    }
}