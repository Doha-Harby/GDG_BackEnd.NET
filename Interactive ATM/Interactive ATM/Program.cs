double balance = 0;
Console.WriteLine( "===== ATM Menu ===== \n1.Check Balance\n2.Deposit\n3.Withdraw\nEnter your choice:");
int choice = int.Parse(Console.ReadLine());
switch (choice)
{
    case 1:
        Console.WriteLine($"your balance is: {balance}");
        break;
    case 2:
        Console.Write("enter a number to deposit:");
        double temp = double.Parse(Console.ReadLine());
        balance += temp;
        Console.WriteLine($"done, now your balance is: {balance}");
        break;
    case 3:
        Console.WriteLine("enter the number to withdraw");
        double temp2 = double.Parse(Console.ReadLine());
        if (balance < temp2)
        {
            Console.WriteLine("your balance less than the amount you want to withdraw");
        }
        else
        {
            balance -= temp2;
            Console.WriteLine("done, now your balance is: ", balance);
        }
        break;
    default:
            Console.WriteLine("you entered an invalid choice");
        break;
}
