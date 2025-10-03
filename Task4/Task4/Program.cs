using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static Answer Search(BoundaryType type, int[] array)
    {
        if (array == null || array.Length == 0)
            return new Answer(0, Array.Empty<int>());

        if (array.Length == 1)
            return new Answer(1, new[] { array[0] });

        var numbers = new List<int>();

        if (IsExtremum(type, array, 0))
            numbers.Add(array[0]);

        for (int i = 1; i < array.Length - 1; i++)
        {
            if (IsExtremum(type, array, i))
                numbers.Add(array[i]);
        }

        if (IsExtremum(type, array, array.Length - 1))
            numbers.Add(array[array.Length - 1]);

        return new Answer(numbers.Count, numbers.ToArray());
    }

    private static bool IsExtremum(BoundaryType type, int[] array, int index)
    {
        if (type == BoundaryType.Max)
        {
            return (index == 0 || array[index] > array[index - 1]) &&
                   (index == array.Length - 1 || array[index] > array[index + 1]);
        }
        else
        {
            return (index == 0 || array[index] < array[index - 1]) &&
                   (index == array.Length - 1 || array[index] < array[index + 1]);
        }
    }

    static int[] GetArray(string msg)
    {
        while (true)
        {
            Console.Write(msg + ": ");
            string[] inputElements = Console.ReadLine().Split();
            List<int> numbers = new List<int>();

            bool hasError = false;

            for (int i = 0; i < inputElements.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(inputElements[i]))
                    continue;

                try
                {
                    numbers.Add(int.Parse(inputElements[i]));
                }
                catch (FormatException)
                {
                    string incorrectSymbol = "In element number " + (i + 1) + " : " + inputElements[i] + "\nIncorrect characters: ";
                    foreach (char ch in inputElements[i])
                    {
                        if (!char.IsDigit(ch) && ch != '-')
                            incorrectSymbol += $"'{ch}' ";
                    }
                    Console.WriteLine("\n!ERROR!\n" + incorrectSymbol);
                    Console.WriteLine("Please try the input again!\n");
                    hasError = true;
                    break;
                }
            }

            if (!hasError)
                return numbers.ToArray();
        }
    }

    static void PrintAnswer(string str, Answer answer) {
        Console.WriteLine(str + ": " + answer.GetCount());
        Console.WriteLine("Detected elements: " + string.Join(", ", answer.GetElements()));
    }

    static void ManuallyProgram() {
        int[] array = GetArray("Enter the array");
        PrintAnswer("Local maxima have been detected", Search(BoundaryType.Max, array));
        PrintAnswer("Local minima have been detected", Search(BoundaryType.Min, array));
        Console.ReadKey();
    }

    static void AutoProgram() {
        List<TestData> testCases = TestDataProvider.GetTestCases();

        foreach (var testCase in testCases) {
            Console.WriteLine($"\n=== Test: {testCase.Description} ===");
            Console.WriteLine($"Array: [{string.Join(", ", testCase.Array)}]");
            PrintAnswer("Local maxima have been detected", Search(BoundaryType.Max, testCase.Array));
            PrintAnswer("Local minima have been detected", Search(BoundaryType.Min, testCase.Array));
        }

    }

    static void Main()
    {
        Console.WriteLine("Select the operating mode:");
        Console.WriteLine("1 - Manually entering an array");
        Console.WriteLine("2 - View the available tests");
        Console.Write("Your choice (1 or 2): ");
        string choice = Console.ReadLine();

        int[] array;
        switch (choice)
        {
            case "1":
                ManuallyProgram();
                break;
            case "2":
                AutoProgram();
                break;
            default:
                Console.WriteLine("Wrong choice. Program 2 starts by default.");
                AutoProgram();
                break;
        }

       
         
    }
}

enum BoundaryType
{
    Min,
    Max
}

class Answer {
    private int count;
    private int[] elements;
    public Answer(int count, int[] elements)
    {
        this.count = count;
        this.elements = elements;
    }

    public int GetCount() { 
        return count;
    }

    public int[] GetElements() { 
        return elements;
    }
}


/*
 ТEST
 */
public class TestData
{
    public int[] Array { get; set; }
    public string Description { get; set; }

    public TestData(int[] array, string description)
    {
        Array = array;
        Description = description;
    }
}

public static class TestDataProvider
{
    public static List<TestData> GetTestCases()
    {
        var testCases = new List<TestData>();

        // 1. Пустые и минимальные массивы
        testCases.Add(new TestData(new int[0], "Пустой массив"));
        testCases.Add(new TestData(new int[] { 1 }, "Массив из одного элемента"));
        testCases.Add(new TestData(new int[] { 5 }, "Массив из одного положительного элемента"));
        testCases.Add(new TestData(new int[] { -3 }, "Массив из одного отрицательного элемента"));
        testCases.Add(new TestData(new int[] { 0 }, "Массив из одного нуля"));

        // 2. Массивы из двух элементов
        testCases.Add(new TestData(new int[] { 1, 2 }, "Два элемента по возрастанию"));
        testCases.Add(new TestData(new int[] { 2, 1 }, "Два элемента по убыванию"));
        testCases.Add(new TestData(new int[] { 5, 5 }, "Два одинаковых элемента"));
        testCases.Add(new TestData(new int[] { -1, -2 }, "Два отрицательных элемента"));
        testCases.Add(new TestData(new int[] { 0, 0 }, "Два нуля"));

        // 3. Простые случаи с явными экстремумами
        testCases.Add(new TestData(new int[] { 1, 3, 2 }, "Простой случай - пик в середине"));
        testCases.Add(new TestData(new int[] { 3, 1, 2 }, "Два локальных минимума"));
        testCases.Add(new TestData(new int[] { 1, 2, 3, 2, 1 }, "Симметричный пик"));
        testCases.Add(new TestData(new int[] { 5, 2, 8, 1, 9 }, "Несколько экстремумов"));

        // 4. Плато и повторяющиеся значения
        testCases.Add(new TestData(new int[] { 1, 2, 2, 1 }, "Плато из двух элементов"));
        testCases.Add(new TestData(new int[] { 1, 2, 2, 2, 1 }, "Плато из трех элементов"));
        testCases.Add(new TestData(new int[] { 1, 1, 1, 1 }, "Все элементы одинаковые"));
        testCases.Add(new TestData(new int[] { 2, 2, 1, 1, 2, 2 }, "Несколько плато"));

        // 5. Знакопеременные последовательности
        testCases.Add(new TestData(new int[] { -1, 1, -1, 1, -1 }, "Знакопеременная последовательность"));
        testCases.Add(new TestData(new int[] { 1, -2, 3, -4, 5 }, "Чередование знаков"));
        testCases.Add(new TestData(new int[] { -5, -3, -1, 0, 2, 4 }, "От отрицательных к положительным"));

        // 6. Случайные, но детерминированные последовательности
        testCases.Add(new TestData(new int[] { 4, 2, 7, 1, 9, 3, 8, 5, 6 }, "Случайная последовательность 1"));
        testCases.Add(new TestData(new int[] { 10, 5, 15, 3, 12, 7, 18, 2 }, "Случайная последовательность 2"));
        testCases.Add(new TestData(new int[] { 1, 4, 2, 5, 3, 6, 4, 7, 5 }, "Волнообразная последовательность"));

        // 7. Большие числа и граничные значения
        testCases.Add(new TestData(new int[] { int.MaxValue, int.MinValue, 0 }, "Граничные значения int"));
        testCases.Add(new TestData(new int[] { 1000000, 999999, 1000001 }, "Большие числа"));
        testCases.Add(new TestData(new int[] { -999999, -1000000, -999998 }, "Большие отрицательные числа"));

        // 8. Специальные паттерны
        testCases.Add(new TestData(new int[] { 1, 2, 3, 4, 5 }, "Строго возрастающая последовательность"));
        testCases.Add(new TestData(new int[] { 5, 4, 3, 2, 1 }, "Строго убывающая последовательность"));
        testCases.Add(new TestData(new int[] { 1, 3, 5, 3, 1, 3, 5 }, "Повторяющийся паттерн"));
        testCases.Add(new TestData(new int[] { 1, 2, 1, 2, 1, 2, 1 }, "Пилообразная последовательность"));

        // 9. Длинные массивы (для производительности)
        testCases.Add(new TestData(CreateAscendingArray(100), "100 элементов по возрастанию"));
        testCases.Add(new TestData(CreateDescendingArray(100), "100 элементов по убыванию"));
        testCases.Add(new TestData(CreateSawtoothArray(50), "Пилообразный массив из 50 элементов"));
        testCases.Add(new TestData(CreateRandomArray(200), "Случайный массив из 200 элементов"));
        testCases.Add(new TestData(CreateLargePlateauArray(1000), "Большое плато из 1000 элементов"));

        return testCases;
    }

    private static int[] CreateAscendingArray(int size)
    {
        var array = new int[size];
        for (int i = 0; i < size; i++) array[i] = i + 1;
        return array;
    }

    private static int[] CreateDescendingArray(int size)
    {
        var array = new int[size];
        for (int i = 0; i < size; i++) array[i] = size - i;
        return array;
    }

    private static int[] CreateSawtoothArray(int size)
    {
        var array = new int[size];
        for (int i = 0; i < size; i++) array[i] = (i % 2 == 0) ? 1 : 3;
        return array;
    }

    private static int[] CreateRandomArray(int size)
    {
        var random = new Random(42);
        var array = new int[size];
        for (int i = 0; i < size; i++) array[i] = random.Next(-100, 100);
        return array;
    }

    private static int[] CreateLargePlateauArray(int size)
    {
        var array = new int[size];
        Array.Fill(array, 5);
        return array;
    }
}