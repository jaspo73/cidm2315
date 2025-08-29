namespace Homework1;

class Program
{
    static void Main(string[] args)
    {
       //4(2.5^2)+(3 * 3.3)=34.9
        //declare and initialize integer variables
        double numberx = 2.5;
        double numbery = 3.3;

        //perforn addition
        double sum = (4 * (numberx * numberx)) + (3 * numbery);

        //display the results
        Console.WriteLine($"x =" + numberx + ", y =" + numbery);
        Console. WriteLine("The value of Z is " + sum);
    }
}
