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
        ///This method is an event handler that updates the velocity and position of a sparrow.
        ///</summary>
        public void Move()
        {
            //TODO: 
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

            base.amountToSteer += Alignment(sparrows) + Cohesion(sparrows) + Avoidance(sparrows);
        }

        ///<summary>
        ///This method is an event handler to calculate and update amountToSteer vector with the amount to steer to flee a chasing raven
        ///This method adds the vector returned by the FleeRaven helper method to amountToSteer to account for a Raven that might be chasing the sparrow.
        ///</summary>
        ///<param name="raven">A Raven object</param>
        public void CalculateRavenAvoidance(Raven raven)
        {
             //TODO: Add the vector returned by FleeRaven to the amountToSteer vector.
             base.amountToSteer += FleeRaven(raven);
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
						Vector2 alignedVelocity = this.Velocity-averageVelocity;
						return alignedVelocity;
        }


        /*4.Normalize the average velocity vector you just calculated. Then multiply by the MaxSpeed (Use the static field in World class).
            This is because we want the sparrows to have the same magnitude.
        5.	Finally, we need set the sparrow to align its velocity to the neighbouring sparrows. 
            To do so, subtract this sparrow’s velocity from the calculated average and normalize again.
        6.	Return the result vector.
        */



        private Vector2 Cohesion (List<Sparrow> sparrows){

        }
        private Vector2 Avoidance (List<Sparrow> sparrows){

        }
        private Vector2 FleeRaven(Raven raven);
        
        //inherits the AppearOnOppositeSide method 
    }
}