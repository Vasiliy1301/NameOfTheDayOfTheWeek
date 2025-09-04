namespace NameOfTheDayOfTheWeek;

public class Program
{
    Console.Write("Enter number for week: ");

    int WeekNumber = Convert.ToInt32(Console.ReadLine());
    string DayOfTheWeek = null;

    if (WeekNumber <= 7 && WeekNumber != 0)
    {
        switch (WeekNumber)
        {
            case 1: DayOfTheWeek = "Monday";
                break;
            case 2: DayOfTheWeek = "Tuesday";
                break;
            case 3: DayOfTheWeek = "Wednesday";
                break;
            case 4: DayOfTheWeek = "Thursday";
                break;
            case 5: DayOfTheWeek = "Friday";
                break;
            case 6: DayOfTheWeek = "Saturday";
                break;
            case 7: DayOfTheWeek = "Sunday";
                break;
        }
    }
    else
    {
        Console.WriteLine("Please enter a valid value between 1 and 7.");
    }

    Console.WriteLine(DayOfTheWeek);
}