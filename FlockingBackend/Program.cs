using System;
using System.Collections.Generic;

namespace FlockingBackend {
    class Program {
			static void Main(string[] args){
				List<Sparrow> ls = new List<Sparrow>();
				for(int i =0; i<World.InitialCount;i++){
					Sparrow sparrows = new Sparrow();
					ls.Add(sparrows);
					Console.WriteLine(sparrows.Position.Vx + ", "+ sparrows.Position.Vy);
					
					sparrows.Move();
				}

			}
		}
}