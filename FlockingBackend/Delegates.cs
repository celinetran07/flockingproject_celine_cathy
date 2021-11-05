using System.Collections.Generic ;

namespace FlockingBackend
{		
		///	<author>Celine Tran</author>
		///	<author>Cathy Tham</author>
    /// <summary> File that declares list of delegates that will be used to subscribe the sparrows/raven to the flock </summary>

    //This delegate will be used to raise the event to calculate the movement vector for each sparrow/the raven
    public delegate void CalculateMoveVector(List<Sparrow> sparrowlist);

    //This delegate will raise the event required to move the sparrows/raven.
    public delegate void MoveBird();

    //This will be used to raise the event required to calculate the vector amount to steer to flee the chasing raven.
    public delegate void CalculateRavenAvoidance(Raven raven);

}