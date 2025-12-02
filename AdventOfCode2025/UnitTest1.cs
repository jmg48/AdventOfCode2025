using AwesomeAssertions;

namespace AdventOfCode2025;

public class Tests
{
    [Test]
    public void Test1_1()
    {
        var dial = 50;
        var password = 0;
        foreach(var line in InputLines(1))
        {
            dial += (line[0] switch { 'L' => -1, 'R' => 1}) * int.Parse(line[1..]);
            dial %= 100;
            if(dial == 0)
            {
                password ++;
            }
        }

        Console.WriteLine(password);
    }

    [Test]
    public void Test1_2()
    {
        var dial = 50;
        var password = 0;
        foreach (var line in InputLines(1))
        {
            var increment = line[0] switch { 'L' => -1, 'R' => 1 };
            var clicks = int.Parse(line[1..]);

            for (var i = 0; i < clicks; i++)
            {
                dial += increment;
                dial %= 100;
                if (dial == 0)
                {
                    password++;
                }
            }
        }

        Console.WriteLine(password);
    }

    private static string[] InputLines(int day) => File.ReadAllLines($"..\\..\\..\\input\\{day:00}.txt");

}
