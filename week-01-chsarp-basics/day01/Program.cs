// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
int age = 23;
bool boy = true;
string name = "Yogananda.v";
double price = 12.5;

var name1 ="yogananda.v";

Console.WriteLine($"Name ;{name},age :{age}, price :{price},{name1}");

Console.WriteLine(boy);
Console.WriteLine(name1);

Console.WriteLine("Enter your name :");
string name3 = Console.ReadLine();

Console.WriteLine($"Your name is {name3}");

Console.WriteLine("Enter number one");
double nume1 = double.Parse(Console.ReadLine());

Console.WriteLine("Enter the number two");
double nume2 = double.Parse(Console.ReadLine());

Console.WriteLine("Choose the operation( + or -)");
string opt = Console.ReadLine();

double result = 0;

switch (opt)
{
    case "+":
    result = nume1 + nume2;
    break;
    case "-":
    result = nume1 - nume2;
    break;

    default :
        Console.WriteLine("Invalid Operator");
        return;
}
Console.WriteLine($"result : {result}");


Console.WriteLine("Enter the number :");

double price1 = double.Parse(Console.ReadLine());

double a;
while(!double.TryParse(Console.ReadLine(),out a ))
{
    Console.WriteLine("Enter a number");
}
