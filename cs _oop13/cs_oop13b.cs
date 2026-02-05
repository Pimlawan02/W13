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
  
  public record Rectangle(double width, double height) : IShaper{

    public double Area() => width * height;
    
    public double Perimeter() => 2 * (width + height);
    
    public void Info(){
      Console.WriteLine($"Rectangle - Width: {width:F2}, Height: {height:F2}, Area: {Area():F2}, Perimeter: {Perimeter():F2} \n");
    }
    
  }
  
  public record Circle(double radius) : IShaper{
    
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