using System;

namespace FlockingBackend
{
		///	<author>Cathy Tham</author>
		///	<author>Celine Tran</author>
    public struct Vector2
    {
        public float Vx{
            get;
        }
        public float Vy{
            get;
        }

        public Vector2(float Vx, float Vy){
            this.Vx = Vx;
            this.Vy = Vy;
        }

    public static Vector2 operator -(Vector2 a, Vector2 b){
        float x,y;
        x = a.Vx - b.Vx;
        y = a.Vy - b.Vy;
        return new Vector2(x,y); 
    }
     public static Vector2 operator +(Vector2 a, Vector2 b){
        float x,y;
        x = a.Vx + b.Vx;
        y = a.Vy + b.Vy;
        return new Vector2(x,y); 
    }
     public static Vector2 operator /(Vector2 a, float b){
        float x,y;
        x = a.Vx / b;
        y = a.Vy / b;
        return new Vector2(x,y); 
    }
     public static Vector2 operator *(Vector2 a, float b){
        float x,y;
        x = a.Vx * b;
        y = a.Vy * b;
        return new Vector2(x,y); 
    }
        /**
            A static DistanceSquared method that takes two Vectors as input 
            and returns a float representing the squared distance between 
            the two Vectors.
        */
        public static float DistanceSquared(Vector2 a, Vector2 b){
            float distance;
            distance = (float)(Math.Pow((a.Vx - b.Vx), 2) + Math.Pow((a.Vy - b.Vy), 2));
            return distance;
        }
        public static Vector2 NormalizeVector(Vector2 v){
            float magnitude = (float)Math.Sqrt((v.Vx*v.Vx) + (v.Vy*v.Vy));
            float x = v.Vx / magnitude;
            float y = v.Vy / magnitude;
            return  new Vector2(x,y);
        }
    }
}