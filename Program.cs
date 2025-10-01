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

//Console.WriteLine("Max number is " + numbers.Max());
//Console.WriteLine("Min number is " + numbers.Min());
//Console.WriteLine("Max number is " + numbers.Max());
//Console.WriteLine("Min number is " + numbers.Min());


// https://lexiconmalmo.sharepoint.com/:v:/s/LexiconUtv_22-250922/ETJHu2w8Ti1NlMGLRWprAwsB2vqZnvrkcF6l8IYcSkl-pA?e=kk3PbC
































