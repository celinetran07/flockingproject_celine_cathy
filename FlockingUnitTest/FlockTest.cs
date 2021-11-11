using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using FlockingBackend;
using System;
//Test if it returns the right method
namespace FlockingUnitTest
{
	[TestClass]
    public class FlockTest
    {
        [TestMethod]
      	public void  TestReturnscalcMovEventMethod()
        {  
			List<Sparrow> sparrows = new List<Sparrow>();
			Sparrow sparrow1 = new Sparrow(2,4,5,6);
            Flock flockObj=new Flock();

			CalculateMoveVector expCalcMovementEvent= sparrow1.CalculateBehaviour;
	
			//Act
            flockObj.Subscribe(sparrow1.CalculateBehaviour,sparrow1.Move,sparrow1.CalculateRavenAvoidance);
            //CalculateMoveVector resultCalcMovementEvent=flockObj.CalculateMoveVector[0];
	
			//Assert
			//Assert.AreEqual(expCalcMovementEvent, flockObj.CalcMovementEvent);
		}
    }
}