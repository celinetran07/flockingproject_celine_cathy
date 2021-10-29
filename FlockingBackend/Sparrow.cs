using System;
using System.Collections.Generic;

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
       
        ///<value> Property <c>Rotation</c> to rotate the Sparrow to face the direction it is moving toward.</value>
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
        /*1.First, you need to calculate the average velocity of the sparrows near this Sparrow.
            To do so, you need to find all the Sparrows that are within this sparrow’s neighbour radius
            (use the World class’s NeighbourRadius property). */
            List<Sparrow> sparrowsCopy = new List<Sparrow>();
            foreach(var sparrow in sparrows){
                if (sparrow.Position.Vx <= World.NeighbourRadius){
                    sparrowsCopy.Add(sparrow);
                }
            }

            //2.For each sparrow in the list, use Vector2.DistanceSquared method calculate the squared distance between this Sparrow’s position and each Sparrow in the list. 
        }



        private Vector2 Cohesion (List<Sparrow> sparrows){

        }
        private Vector2 Avoidance (List<Sparrow> sparrows){

        }
        private Vector2 FleeRaven(Raven raven);
        
        //inherits the AppearOnOppositeSide method 
    }
}