using System.Collections.Generic;
using System;
namespace FlockingBackend {
    class Program {
			static void Main(string[] args){
					Raven raven = new Raven(3,5,1,6);
					
					Sparrow sparrow1 = new Sparrow(15,16,6,1);
					Sparrow sparrow2 = new Sparrow(8,10,2,3);
					Sparrow sparrow3= new Sparrow(2,4,5,6);

					List<Sparrow> ls = new List<Sparrow>();
						ls.Add(sparrow1);
						ls.Add(sparrow2);
						ls.Add(sparrow3);
			
						raven.CalculateBehaviour(ls);
			
			}
		}
}