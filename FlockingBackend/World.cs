using System;
using System.Collections.Generic ;

namespace FlockingBackend
{		
		///	<author>Cathy Tham</author>
		///	<author>Celine Tran</author>
    public class World
    {
        /*private Flock object field, public getter-only properties 
        *for a list of Sparrow objects and a Raven object
        */
        private Flock flockObj;
        public List<Sparrow> SparrowListObj{ get;}

        public Raven RavenObj{ get;}

        public static int InitialCount{get;}
        public static int Width{get;}
        public static int Height{get; }
        public static int MaxSpeed{get;}
        public static int NeighbourRadius{get;}
        public static int AvoidanceRadius{get;}

        ///<summary>
        ///This static constructor that sets the following static getter only properties.
        ///</summary>
        static World(){
            //number of sparrows
            InitialCount = 150;
            //Width of the canvas (“world”)
            Width = 1000; 
            //Height of the canvas
            Height = 500;
            //Max speed of the birds
            MaxSpeed = 4; 
            //Radius used to determine if a bird is a neighbour
            NeighbourRadius = 100; 
            //Radius used to determine if a bird is too close
            AvoidanceRadius=50;

        }

        ///<summary>
        ///This constructor initializes the Flock object and List<Sparrow>.
        ///The list is populated with Sparrows at random position
        ///</summary>
        public World(){
            Random rnd = new Random();
            flockObj=new Flock();


            //int randVx=rnd.Next(0, Width);
            //int randVy=rnd.Next(0, Height);

            //The list should be populated with Sparrows at random positions on the screen
            SparrowListObj=new List<Sparrow>();
            for(int i=0; i<InitialCount; i++){
                Sparrow sparrow=new Sparrow();
                SparrowListObj.Add(sparrow);
            }
            
            //Each Sparrow in the list must also subscribe to the Flock by calling the Flock’s Subscribe method with the 3 event handler methods of the Sparrow class
            foreach(var sparrow in SparrowListObj){
            flockObj.Subscribe(sparrow.CalculateBehaviour,sparrow.Move,sparrow.CalculateRavenAvoidance);
            }
            //Subscribe it to the Flock via the Flock object’s subscribe method and pass the 2 event handler methods to the subscribe method
            //flockObj.Subscribe(RavenObj.CalculateBehaviour,RavenObj.Move);
        }

        ///<summary>
        ///This method invokes the Flock’s RaiseMoveEvents method and passes the List<Sparrow> and Raven object to it
        ///</summary>
        public void Update(){
            flockObj.RaiseMoveEvents(SparrowListObj, RavenObj);

        }
    }
}
