// Goal is to ask the user their first name. If it's Tim or Timothy (any case), greet them as Professor. Otherwise, greet them as Student.

Console.Write("Please write your first name: ");

string firstName = Console.ReadLine();

//First option is to use a switch statement

//switch (firstName.ToLower())
//{
//    case "tim" or "timothy":
//        Console.WriteLine("Hello Professor!");
//        break;
//    default:
//        Console.WriteLine("Hello Student!");
//        break;
//}

// Second option is to use an if statement

if (firstName.ToLower() == "tim" || firstName.ToLower() == "timothy")
{
    Console.WriteLine("Hello Professor!");
}
else
{
    Console.WriteLine("Hello Student!");
}
