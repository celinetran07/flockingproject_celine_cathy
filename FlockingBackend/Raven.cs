using System;
using System.Collections.Generic;

namespace FlockingBackend
{
		///	<author>Cathy Tham</author>
		///	<author>Celine Tran</author>
    ///	<summary> This class is used to represent a single raven. </summary>
    public class Raven:Bird
    {
			/// <summary> Constructor invoking the bird class's constructor. </summary>
        public Raven():base()
        {
        }
				/// <summary> Constructor invoking the bird class's test constructor. </summary>
        public Raven(int positionVx, int positionVy, int velocityVx, int velocityVy)
        :base(positionVx,positionVy,velocityVx,velocityVy)
        {
        }

        ///	<summary> Property <c>Rotation</c> to rotate the Sparrow to face the direction it is moving toward. </summary>
        public override float Rotation
        {
            get{
                return (float)Math.Atan2(this.Velocity.Vy, this.Velocity.Vx); 
            }
        }


        ///	<summary> This method is an event handler to calculate the amountToSteer vector for the raven. </summary>
        ///	<param name="sparrows">List of sparrows</param>
        public override void CalculateBehaviour(List<Sparrow> sparrows) 
        {
            base.amountToSteer = ChaseSparrow(sparrows);
        }


        ///<summary> This method is a private helper methods to implement chase sparrows. </summary>
        ///<param name="sparrows">List of sparrows</param>
        private Vector2 ChaseSparrow (List<Sparrow> sparrows){
            Vector2 sparrowNearest = new Vector2(0,0);
						Vector2 resultVector = new Vector2(0,0);
           
            //Set the amountToSteer vector with the vector returned by the ChaseSparrow.
            foreach(Sparrow sparrow in sparrows){
                var distanceSquared = Vector2.DistanceSquared(this.Position, sparrow.Position);
            		//Check if the squared distance calculated in the previous step is less than the squared avoidance radius 	
                if (distanceSquared < Math.Pow(World.AvoidanceRadius,2)  && distanceSquared !=0){  
                    //set that sparrow as the nearest to the raven.
                    sparrowNearest = sparrow.Position; 
                }
                else{
                    //If there is no sparrow that is close enough to the raven, return the default vector 
                    return sparrowNearest;
                }
            }
                //If the nearest sparrow is not null, calculate the difference between the nearest sparrow’s position and the raven’s position.
                //Return the calculated difference.
                return this.Position - sparrowNearest ;
            
        }
    }
}
