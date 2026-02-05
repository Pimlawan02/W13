using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HelloWorld
{
  public interface IShaper {
    double Area();
    double Perimeter();
    void Info();
  }
  
  public struct Rectangle : IShaper{
    public double width;
    public double height;
    
    public Rectangle(double width, double height){
      this.width = width;
      this.height = height;
    }
    
    public double Area() => width * height;
    
    public double Perimeter() => 2 * (width + height);
    
    public void Info(){
      Console.WriteLine($"Rectangle - Width: {width:F2}, Height: {height:F2}, Area: {Area():F2}, Perimeter: {Perimeter():F2} \n");
    }
    
  }
  
  public struct Circle : IShaper{
    public double radius;
    
    public Circle(double radius){
      this.radius = radius;
    }
    
    public double Area() => Math.PI * radius * radius;
    
    public double Perimeter() => 2 * Math.PI * radius;
    
    public void Info(){
      Console.WriteLine($"Circle - Radius: {radius:F2}, Area: {Area():F2}, Perimeter: {Perimeter():F2} \n ");
    }
    
    
  }
  
  
	public class Program
	{
		public static void Main(string[] args)
		{
			var r = new Rectangle(5, 5);
			r.Info();
			
			var c = new Circle(5);
			c.Info();
		}
	}
}