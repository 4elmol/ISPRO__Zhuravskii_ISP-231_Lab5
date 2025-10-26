using System.Xml.Linq;
using System.ComponentModel.DataAnnotations;
namespace Zhuravskii_ISP_231_Lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Шаг 1
            //void SayHello() => Console.WriteLine("Hello, World!");
            //SayHello();

            //void Game()
            //{
            //    string myGame = "GTA V";
            //    Console.WriteLine(myGame);
            //}
            //Game();

            //Console.Write("Введите своё имя: ");
            //string? name = Console.ReadLine();
            //Console.Write("Введите ваш язык (русский, немецкий, английский): ");
            //string? language = Console.ReadLine()!.ToLower();
            //void SayhelloRu() => Console.WriteLine($"Привет, {name}!");
            //void SayhelloEn() => Console.WriteLine($"Hello, {name}!");
            //void SayhelloDe() => Console.WriteLine($"Guten Tag, {name}!");
            //switch (language)
            //{
            //    case "английский": SayhelloEn(); break;
            //    case "русский": SayhelloRu(); break;
            //    case "немецкий": SayhelloDe(); break;
            //    default: Console.WriteLine("Язык не найден!"); ; break;
            //}

            //void Print(string message)
            //{
            //    Console.WriteLine(message);
            //}
            //Print(message: "Привет");
            //Console.WriteLine("Как тебя зовут?");
            //Console.Write("Введите своё имя: ");
            //string? name = Console.ReadLine();
            //Print(message: $"Твоё имя: {name}");

            //void Sum(int x, int y)
            //{
            //    int result = x + y;
            //    Console.WriteLine($"{x} + {y} = {result}");
            //}
            //Sum(10, 20);
            //Console.Write("Введите переменную x: ");
            //int x = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите переменную y: ");
            //int y = Convert.ToInt32(Console.ReadLine());
            //Sum(x, y);

            //void Person(string name, int age = 18, string vuz = "ВФ ВолГУ") => 
            //    Console.WriteLine($"Имя: {name}\nВозраст: {age}\nВуз: {vuz}");
            //Person(name: "Александр");
            //Person(name: "Иван", age: 30);
            //Person(name: "Дмитрий", age: 20, vuz: "МГУ");
            //Person(age: 30, name: "Иван");
            //Person(vuz: "МГУ", age: 20, name: "Дмитрий");

            //Шаг 2
            //string GetMessage()
            //{
            //    return "Hello";
            //}
            //Console.WriteLine(GetMessage());

            //int Sum(int a, int b)
            //{
            //    return a + b;
            //}
            //Sum(10, 20);
            //int number = Convert.ToInt32(Console.ReadLine());
            //void CheckValue(int number)
            //{
            //    if (number < 0)
            //    {
            //        Console.WriteLine("Отрицательно число");
            //        return;
            //    }
            //    Console.WriteLine("Положительное число");
            //}
            //CheckValue(number);

            //string Getmessage()
            //{
            //    return "Hello";
            //}
            //void PrintMessage(string message)
            //{
            //    Console.WriteLine(message);
            //}
            //PrintMessage(Getmessage());

            //void PrintPerson(string name, int age)
            //{
            //    if (age > 120 || age < 1)
            //    {
            //        Console.WriteLine("Недопустимый возраст");
            //        return;
            //    }
            //    Console.WriteLine($"Имя: {name} Возраст: {age}");
            //}
            //PrintPerson(name: "Алексей", age: 32);
            //PrintPerson(name: "Dunkan", age: 1234);

            //Шаг 3
            //Random random = new Random();
            //int number = random.Next(0, 100);
            //Console.WriteLine($"Случайное число: {number}");
            //double randomDouble = random.NextDouble();
            //Console.WriteLine($"Случайное число: {randomDouble}");

            //Шаг 4
            //void ShowWelcomeMessage() => 
            //    Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");
            //void ShowGoodbyeMessage() => 
            //    Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");
            //string GetWeather()
            //{
            //    string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
            //    Random random = new Random();
            //    int index = random.Next(weathers.Length);
            //    return weathers[index];
            //}
            //ShowWelcomeMessage();
            //string currentWeather = GetWeather();
            //Console.WriteLine($"Погода на сегодня: {currentWeather}");
            //ShowGoodbyeMessage();

            //Шаг 5
            //int Factorial(int n)
            //{
            //    if (n == 1) return 1;
            //    return n * Factorial(n - 1);
            //}
            //int factorial1 = Factorial(n: 4);
            //int factorial2 = Factorial(n: 5);
            //int factorial3 = Factorial(n: 6);
            //Console.WriteLine($"Факториал числа 4 = {factorial1}");
            //Console.WriteLine($"Факториал числа 5 = {factorial2}");
            //Console.WriteLine($"Факториал числа 6 = {factorial3}");

            //Шаг 7
            //void Compare(int[] numbers1, int[] numbers2)
            //{
            //    int numbers1Sum = Sum(numbers1);
            //    int numbers2Sum = Sum(numbers2);

            //    if (numbers1Sum > numbers2Sum)
            //        Console.WriteLine("сумма чисел из массива numbers1 больше");
            //    else if (numbers1Sum < numbers2Sum)
            //        Console.WriteLine("сумма чисел из массива numbers2 больше");
            //    else
            //        Console.WriteLine("сумма чисел обоих массивов равны");

            //    int Sum(int[] numbers)
            //    {
            //        int result = 0;
            //        foreach (int number in numbers)
            //            result += number;
            //        return result;
            //    }
            //}
            //int[] numbers1 = [1, 2, 3];
            //int[] numbers2 = [3, 4, 5, 6, 7];
            //Compare(numbers1, numbers2);

            //Шаг 8
            //int Sum(int[] numbers)
            //{
            //    int limit = 0;
            //    int result = 0;
            //    foreach (int number in numbers)
            //    {
            //        if (IsPassed(number, limit)) result += number;
            //    }
            //    return result;

            //    static bool IsPassed(int number, int lim)
            //    {
            //        return number > lim;
            //    }
            //}
            //int[] numbers1 = [-3, -2, -1, 0, 1, 2, 3];
            //int[] numbers2 = [3, -4, 5, -6, 7];
            //Console.WriteLine(Sum(numbers1));
            //Console.WriteLine(Sum(numbers2));

            //САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ
            //Задание 1 Тест
            //1. Ничего
            //2. void ShowWelcomeMessage()
            //3. Метод вызовет ошибку компиляции
            //4. void PrintNumber(int number)
            //5. PrintMessage('Hello, World!') 

            //Задание 2
            //void GreetUser(string name)
            //{
            //    Console.WriteLine($"Привет, {name}! Добро пожаловать в программу! :)");
            //}
            //Console.Write("Введите своё имя: ");
            //string name = Console.ReadLine();
            //GreetUser(name);

            //Задание 3
            //double Add(double a, double b)
            //{
            //    return a + b;
            //}
            //Console.Write("Введите первое число: ");
            //double a = double.Parse(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //double b = double.Parse(Console.ReadLine());
            //Console.WriteLine($"Сумма чисел - {Add(a, b)}");

            //Задание 4
            //bool IsEven(int chislo)
            //{
            //    if (chislo % 2 == 0)
            //    {
            //        return true;
            //    }
            //    return false;
            //}
            //Console.WriteLine($"Четное - {IsEven(32)}");


            //Задание 5
            //double FindMax(double[] cow)
            //{
            //    double max = cow[0];
            //    foreach (var i in cow)
            //    {
            //        if (i >= max)
            //        {
            //            max = i;
            //        }
            //    }
            //    return max;
            //}
            //double[] woc = [3.8, 4.7, 6.2, 5.0, -23.9, 10.0, -52.3];
            //Console.WriteLine($"Максимальный элемент массива - {FindMax(woc)}");

            //Задание 6
            //double ConvertCelsiusToFahrenheit(double cel)
            //{
            //    double far = cel * 1.8 + 32;
            //    return far;
            //}
            //Console.Write("Введите температуру в градусах Цельсия: ");
            //double cel1 = double.Parse(Console.ReadLine());
            //Console.WriteLine($"В градусах Фаренгейта - {ConvertCelsiusToFahrenheit(cel1)} F");

            //Задание 7
            //int CountVowels(string text)
            //{
            //    var count = 0;
            //    foreach (var i in text.ToLower())
            //    {
            //        foreach (var j in "aeiou")
            //        {
            //            if (i == j)
            //            {
            //                count++;
            //            }
            //        }
            //    }
            //    return count;
            //}
            //Console.Write("Введите строку: ");
            //string les = Console.ReadLine();
            //Console.WriteLine($"Количество гласных в тексте - {CountVowels(les)}");

            //Задание 8
            //string GeneratePassword(int length)
            //{
            //    Random random = new Random();
            //    string parol = "";

            //    for (int i = 0; i < length; i++)
            //    {
            //        int orel = random.Next(0, 3);
            //        switch (orel)
            //        {
            //            case 0:
            //                parol += (char)random.Next('A', 'Z' - 1);
            //                break;
            //            case 1:
            //                parol += (char)random.Next('a', 'z' - 1);
            //                break;
            //            case 2:
            //                parol += random.Next(0, 10);
            //                break;
            //        }
            //    }
            //    return parol;
            //}
            //Console.Write("Введите длину пароля: ");
            //int length = int.Parse(Console.ReadLine());
            //Console.WriteLine($"Ваш пароль - {GeneratePassword(length)}");

            //Задание 9
            //bool IsPalindrome(string less)
            //{
            //    string a = "";
            //    string b = "";
            //    for (var i = 0; i < less.Length; i++)
            //    {
            //        if (less[i] != ' ')
            //        {
            //            a += less.ToLower()[i];
            //        }
            //        else
            //        {
            //            continue;
            //        }
            //    }
            //    for (var i = less.Length - 1; i >= 0; i--)
            //    {
            //        if (less[i] != ' ')
            //        {
            //            b += less.ToLower()[i];
            //        }
            //        else
            //        {
            //            continue;
            //        }
            //    }
            //    return a == b;
            //}
            //Console.Write("Введите текст: ");
            //string b = Console.ReadLine();
            //Console.WriteLine($"Палиндром - {IsPalindrome(b)}");

            //Задание 10
            //object[] ReverseArray(object[] cow)
            //{
            //    object[] woc = new object[cow.Length];
            //    int length = cow.Length;
            //    int count = 0;
            //    for (int i = length - 1; i >= 0; i--)
            //    {
            //        woc[count] = cow[i];
            //        count++;
            //    }
            //    return woc;
            //}
            //object[] cow = ["asa", 32, 21.4, true, "'Сегодня чудесный день'", false];
            //foreach (var i in ReverseArray(cow))
            //{
            //    Console.Write($"{i} ");
            //}
            //Console.WriteLine();

            //Задание 11
            //Console.Write("Выберите операцию на калькуляторе: 1 - Сложение, 2 - Вычитание, 3 - Умножение, 4 - Деление, 5 - Выход из калькулятора: ");
            //string op = Console.ReadLine();
            //switch (op)
            //{     
            //    case "1":
            //    case "2":
            //    case "3":
            //    case "4":
            //        Console.Write("Введите первое число: ");
            //        double num1 = double.Parse(Console.ReadLine());
            //        Console.Write("Введите второе число: ");
            //        double num2 = double.Parse(Console.ReadLine());
            //        double result = op switch
            //        {
            //            "1" => sum1(num1, num2),
            //            "2" => raz1(num1, num2),
            //            "3" => ymn1(num1, num2),
            //            "4" => del1(num1, num2),
            //        };
            //        Console.WriteLine($"Ответ - {result}");
            //        break;
            //    case "5":
            //        Console.WriteLine("До скорой встречи!");
            //        break;
            //    default:
            //        Console.WriteLine("Такой операции не существует, попробуйте снова!");
            //        break;

            //}
            //double sum1(double a, double b) => a + b;
            //double raz1(double a, double b) => a - b;
            //double ymn1(double a, double b) => a * b;
            //double del1(double a, double b)
            //{
            //    if (b == 0)
            //    {
            //        Console.WriteLine("Делить на ноль нельзя");
            //        return 0;
            //    }
            //    return a / b;
            //}

            //Задание 12
            //bool IsPrime(int chisloo)
            //{
            //    if (chisloo <= 1) return false;
            //    if (chisloo == 2) return true;
            //    if (chisloo % 2 == 0) return false;
            //    for (int i = 3; i < chisloo; i++)
            //    {
            //        if (chisloo % i == 0)
            //            return false;
            //    }
            //    return true;
            //}
            //void PrintPrimesUpTo(int n)
            //{
            //    for (int i = 2; i <= n; i++)
            //    {
            //        if (IsPrime(i))
            //        {
            //            Console.Write($"{i} ");
            //        }
            //    }
            //}
            //Console.Write("Введите число n: ");
            //int n = int.Parse(Console.ReadLine());
            //PrintPrimesUpTo(n);
        }
    }
}
