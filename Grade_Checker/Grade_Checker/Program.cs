Console.WriteLine("enter your degree");
bool isValid = int.TryParse(Console.ReadLine(), out int degree);
if (!isValid)
{
    Console.WriteLine("invalid input only numbers are allowed");
}
else if (degree > 100 || degree < 0)
{
    Console.WriteLine("invalid degree");
}
else if (degree >= 90)
{  
    Console.WriteLine("A");     
}
else if(degree >= 80)
{
    Console.WriteLine("B");
}
else if (degree >= 70)
{
    Console.WriteLine("C");
}
else if (degree >= 60)
{
    Console.WriteLine("D");
}
else
{
    Console.WriteLine("F");
}