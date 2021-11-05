using System;
using System.Collections.Generic;

namespace FlockingBackend
{
    ///<summary>
    ///This class is used to represent a single raven. 
    ///This class is just a starting point. Complete the TODO sections
    ///</summary>
    public class Raven:Bird
    {

        //TODO: Add the constructor, properties and fields as specified in the instructions document.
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
        ///This method is an event handler to calculate the amountToSteer vector for the raven. 
        ///</summary>
        ///<param name="sparrows">List of sparrows</param>
        public override void CalculateBehaviour(List<Sparrow> sparrows) 
        {
            base.amountToSteer = ChaseSparrow(sparrows);
        }

         //TODO: Code the following private helper methods to implement chase sparrows.
        //The method header are declared below:
        ///<summary>
        ///This method is a private helper methods to implement chase sparrows.
        ///</summary>
        ///<param name="sparrows">List of sparrows</param>
        private Vector2 ChaseSparrow (List<Sparrow> sparrows){
            Vector2 sparrowNearest = new Vector2(0,0);
			Vector2 resultVector = new Vector2(0,0);
            Vector2 emptyVector = new Vector2(0,0);
            //TODO: Set the amountToSteer vector with the vector returned by the ChaseSparrow.
            //That is, for each sparrow, calculate the squared distance 
            //between the raven’s position and the sparrow’s position.
            foreach(Sparrow sparrow in sparrows){
                var distanceSquared = Vector2.DistanceSquared(this.Position, sparrow.Position);
            	//If the squared distance calculated in the previous 
                //step is less than the squared avoidance radius 	
                if (distanceSquared < World.AvoidanceRadius && distanceSquared !=0){  
                    //set that sparrow as the nearest to the raven.
                    sparrowNearest=sparrow.Position; 
                }
                else{
                    //o	If there is no sparrow that is close enough to the raven 
                    //(i.e. the nearest sparrow is null) just return the default vector (with 0,0 components)
                    return emptyVector;
                }
            }
            if(true){
                //If the nearest sparrow is not null, calculate the difference between the nearest sparrow’s position and the raven’s position.
                //Return the calculated difference.
                return sparrowNearest-this.Position;
            }
        }

    }
}
