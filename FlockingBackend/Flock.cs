using System;
using System.Collections.Generic;

namespace FlockingBackend
{
    ///<summary>
    ///This class is the subscriber class that each bird subscribes to. The class also raises the events to calculate movement vector and move the birds.
    ///This class is just a starting point. Complete the TODO sections
    ///</summary>
    public class Flock
    {
        //TODO: Add the events. See instructions for details
        //raised to calculate the vector amount to steer for each sparrow or raven.
        public event CalculateMoveVector CalcMovementEvent;

        //raised to calculate the amount to steer to flee the raven.
        public event CalculateRavenAvoidance CalcRavenFleeEvent;

        //raised to move the sparrows/raven.
        public event MoveBird MoveEvent;

        //TODO: Add a Subscribe method that takes as input a CalculateMoveVector delegate instance, 
        //a MoveBird delegate instance and an optional CalculateRavenAvoidance delegate instance and
        // subscribes them to the corresponding events     
        public void Subscribe(CalculateMoveVector calcMovEvent,MoveBird moveEvent, CalculateRavenAvoidance calcRavenFleeEvent=null){
            CalcMovementEvent+=calcMovEvent;
            MoveEvent+=moveEvent;
            if(calcRavenFleeEvent!=null){
            CalcRavenFleeEvent+=calcRavenFleeEvent;
            }
        }

        ///<summary>
        ///This method raises the calculate and move events
        ///</summary>
        ///<param name="sparrows">List of Sparrow objects</param>
        ///<param name="raven">A Raven object</param>
        public void RaiseMoveEvents(List<Sparrow> sparrows, Raven raven)
        {
            //TODO
            CalcMovementEvent?.Invoke(sparrows);
            MoveEvent?.Invoke();
            CalcRavenFleeEvent?.Invoke(raven);

        }

        
    }
}