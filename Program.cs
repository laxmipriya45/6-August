

using System;
namespace Stud 
{
	class Student
	{
		string name;

		public Student(string name)
		{
			this.name = name;

		}
		public Student(Student other)// copy constructor
		{
			this.name = other.name;
		}
		public void Showdetails()
		{
			Console.WriteLine("Name: " + name);

		}
	}
	class Program
	{
		static void Main(string[] args)
		{
			Student d1 = new Student("priya");
			Student d2 = new Student(d1);
			d2.Showdetails();

		}
	}
}

/*class Demo
{
	static Demo()
	{
		Console.WriteLine("static constructor");

	}
	public Demo()
	{
		Console.WriteLine("normal constructor");
	}

	public static void Main(String[] args)
	{
		Demo demo1= new Demo();
		Demo demo2= new Demo();
	}
}
	*/

/*
 class Demo
{
	string name;
	int age;
	public Demo(string name, int age)
	{
		this.name = name;
		this.age = age;
		Console.WriteLine("name: " + name + ", age: " + age);

	}
	public static void Main(String[] args) // parameterized constructor
	{
		Demo d1 = new Demo("priya", 22);
	
	}
} */

/*
class Marco
{
	string name;
	public Marco(string name)
	{
		this.name = name;
	}
	public Marco(Marco other)
	{
		this.name=other.name;// copy constructor
	}
	public void Display()
	{
		Console.WriteLine("name: " + name);
	}
	public static void Main(string[] args)
	{
		Marco m1 = new Marco("priya");
		Marco m2 = new Marco(m1);

		m2.Display();
	} }
 */



/*
class Hello
{
	static int a = 10;
	static int b = 20;
	public Int16 v = 33000;
	static Hello()
	{
		Console.WriteLine(a+b);  //static constructor
	}

	public static void Main(string[] args)
	{
		// Access static members
		Hello h = new Hello();
		
	}
}*/

/*
class Myclass
{
	private Myclass()
	{
		Console.WriteLine("private constructor");// private constructor
	}
	public static void Main(String[] args)
	{
	Myclass m = new Myclass();
	}
} 
*/
/*
class Test
{
	public const string Country = "India";   // Always same, fixed
	public readonly string Name;             // Set once per object

	public Test(string name)
	{
		Name = name;  // You can set it once here
	}
	public static void Main(string[] args)
	{
		Console.WriteLine("Country: " + Country);
		
	}
} */

/*
using System;

class Program
{
	static void Main()
	{
		var x = "Hello";       // Compiler knows x is a string
		dynamic y = "World";   // Runtime decides type

		Console.WriteLine(x.Length);  // Works fine

		// dynamic allows type change
		
		y = 1234;
		// Console.WriteLine(y.Length);  // ❌ Runtime error if you uncomment this

		Console.WriteLine(y);  // Prints: 123
	}
}
*/