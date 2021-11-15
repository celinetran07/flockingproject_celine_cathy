using System.Collections.Generic;
using System;
namespace FlockingBackend {
    class Program {
			static void Main(string[] args){
					Sparrow sparrow = new Sparrow(2,4,5,6);
					Raven raven = new Raven(3,5,1,6);
					List<Sparrow> ls = new List<Sparrow>();
					World world=new World();
					for(int i =0; i<3;i++){
						Sparrow sparrows = new Sparrow(2,4,5,6);
						ls.Add(sparrows);
						//sparrows.Move();
						// Console.WriteLine("sparrow before"+sparrow.Position.Vx+","+sparrow.Position.Vy);
						// Console.WriteLine("sparrow after flee"+sparrow.FleeRaven(raven).Vx+","+sparrow.FleeRaven(raven).Vy);
						//raven.Move();
						//sparrow.CalculateRavenAvoidance(raven);
				}
				sparrow.CalculateBehaviour(ls);
				sparrow.CalculateRavenAvoidance(raven);
				//raven.CalculateBehaviour(ls);
			
			}
		}
}