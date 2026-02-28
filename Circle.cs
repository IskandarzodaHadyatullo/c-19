namespace D;
  public class Circle : Shape
{
    public double radius{get; set;}
    public double PI{get; set;} =3.14;


    public Circle (double redius) 
    {
        radius = redius;
        
    }



    public override double Area()
    {
     return PI * radius* radius;
    }


        public override double Perimeter()
    {
     return PI * 2* radius;
    }

    



}