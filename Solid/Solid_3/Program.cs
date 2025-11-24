using System;
// Порушення принципу Liskov Substitution Principle (LSP)
class Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public int GetRectangleArea()
    {
        return Width * Height;
    }
}

class Square 
{
public int Side { get; set; }
    
    public int GetArea()
    {
        return Side * Side;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Rectangle rect = new Rectangle();
            rect.Width = 5;
            rect.Height = 10;

            Console.WriteLine(rect.GetRectangleArea());
            //Відповідь 100? Що не так???
          
            Square sq = new Square();
            sq.Side = 10; 
            Console.WriteLine($"Площа Квадрата (10x10): {sq.GetArea()}");
            Console.ReadKey();
        }
    }
}