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

   

        ///<summary>
        ///This method is an event handler that updates the velocity and position of a raven.
        ///</summary>
        public void Move()
        {
            //TODO: 
        }
        ///<summary>
        ///This method is an event handler to calculate and set amountToSteer vector
        ///</summary>
        ///<param name="sparrows">List of sparrows</param>
        public void CalculateBehaviour(List<Sparrow> sparrows) 
        {
            //TODO: Set the amountToSteer vector with the vector returned by the ChaseSparrow.
        }

    }
}
