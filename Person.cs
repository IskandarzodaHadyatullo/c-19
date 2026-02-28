namespace a;

public abstract class Person
{
    public int Age { get; set; }

    public void Greet()
    {
        Console.WriteLine("Hello!");
        Console.WriteLine("Hello!");
    }

    public void SetAge(int age)
    {
        Age = age;
    }
}