//List<int> numbers = new List<int> { 1, 10, -8, 20, 2, 3  };

//int max = 0;

//foreach(int number in numbers)
//{
//    if(number > max)
//    {
//        max = number;
//    }
//}


//Console.WriteLine("max number using loop is " + max);
//Console.WriteLine("mav number using Linq is " + numbers.Max());


List<int> numbers = new List<int> { 12, 05, 31, 41, 11, 05, 01 };

int max = 0;

int min = 100;

foreach (int number in numbers)
{
    if(number > max)
    {
        max= number;
    }
    if (number < min)
     { 
        min = number;   
    }
}

Console.WriteLine("Max number using loop is " + max);
Console.WriteLine("Min number using loop is " + min);

Console.WriteLine("Max number is " + numbers.Max());
Console.WriteLine("Min number is " + numbers.Min());































