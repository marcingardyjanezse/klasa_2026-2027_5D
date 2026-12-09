using MyMathNamespace;

Console.WriteLine("Podaj a: ");
int a = int.Parse(Console.ReadLine());
Console.WriteLine("Podaj b: ");
int b = int.Parse(Console.ReadLine());

MyMath m = new MyMath();

int c = m.Add(a, b);
Console.WriteLine("Suma wynosi: " + c);

