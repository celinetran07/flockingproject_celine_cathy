using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using FlockingBackend;
using System;

namespace FlockingUnitTest
{
		[TestClass]
    public class SparrowTest
    {
			
				[TestMethod]
      	public void TestAlignmentWithResult()
        {  
					//Arrange 
					List<Sparrow> sparrows = new List<Sparrow>();
					Sparrow sparrow1 = new Sparrow(2,4,5,6);
					Sparrow sparrow2 = new Sparrow(4,5,6,7);
					Sparrow sparrow3 = new Sparrow(8,9,10,11);
					sparrows.Add(sparrow2);
					sparrows.Add(sparrow3);
					float expX = -0.614f;
       		float expY = -0.789f;
					//Act
 					Vector2 result = sparrow1.Alignment(sparrows);
					//Assert
					Assert.AreEqual(expX, result.Vx, 0.01);
					Assert.AreEqual(expY, result.Vy, 0.01);		
				} 

				[TestMethod]
      	public void TestAlignmentReturnsDefaultVector()
        {  
					//Arrange 
					List<Sparrow> sparrows = new List<Sparrow>();
					Sparrow sparrow1 = new Sparrow(2,4,5,6);
					Sparrow sparrow2 = new Sparrow(110,130,6,7);
					Sparrow sparrow3 = new Sparrow(330,400,10,11);
					sparrows.Add(sparrow2);
					sparrows.Add(sparrow3);
					float expX = 0f;
       		float expY = 0f;
					//Act
 					Vector2 result = sparrow1.Alignment(sparrows);
					//Assert
					Assert.AreEqual(expX, result.Vx, 0.01);
					Assert.AreEqual(expY, result.Vy, 0.01);		
				} 


				[TestMethod]
      	public void TestCohesionWithResult()
        {  
					List<Sparrow> sparrows = new List<Sparrow>();
					Sparrow sparrow1 = new Sparrow(2,4,5,6);
					Sparrow sparrow2 = new Sparrow(4,5,6,7);
					Sparrow sparrow3 = new Sparrow(8,9,10,11);
					sparrows.Add(sparrow2);
					sparrows.Add(sparrow3);
					float expX = -0.447f;
       		float expY = -0.894f;
					//Act
 					Vector2 result = sparrow1.Cohesion(sparrows);
					//Assert
					Assert.AreEqual(expX, result.Vx, 0.01);
					Assert.AreEqual(expY, result.Vy, 0.01);	
				} 

				[TestMethod]
      	public void TestCohesionReturnsDefaultVector()
        {  
					List<Sparrow> sparrows = new List<Sparrow>();
					Sparrow sparrow1 = new Sparrow(2,4,5,6);
					Sparrow sparrow2 = new Sparrow(2,4,5,6);
					Sparrow sparrow3 = new Sparrow(2,4,5,6);
					sparrows.Add(sparrow2);
					sparrows.Add(sparrow3);
					float expX = 0f;
       		float expY = 0f;
					//Act
 					Vector2 result = sparrow1.Cohesion(sparrows);
					//Assert
					Assert.AreEqual(expX, result.Vx, 0.01);
					Assert.AreEqual(expY, result.Vy, 0.01);	
				} 


				[TestMethod]
      	public void  TestAvoidance()
        {  
				} 

				[TestMethod]
      	public void  TestFleeRaven()
        {  
				}

					[TestMethod]
      	public void  TestCalculateBehaviour()
        {  
				}
					[TestMethod]
      	public void  TestCalculateRavenAvoidance()
        {  
				}


    }
}