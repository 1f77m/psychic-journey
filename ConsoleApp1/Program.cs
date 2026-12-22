// Виведіть на екран цитату Б'ярна Страуструпа:
// "It's easy to win forgiveness for being wrong; being right is what gets you into real trouble".
//Console.WriteLine("It's easy to win forgiveness for being wrong;");
//Console.WriteLine("\tbeing right is what gets you into real trouble.");
//Console.WriteLine("Bjarne Stroustrup");

//Користувач вводить з клавіатури п'ять чисел.
//Необхідно знайти суму чисел, максимум і мінімум із п'яти чисел, добуток чисел. Результат обчислень вивести на екран.
//int num = Convert.ToInt32(Console.ReadLine());
//int sum = num;
//int min = num;
//int max = num;
//int multiply = 1 * num;
//for (int i = 0; i < 4; i++)
//{
//    int temp = Convert.ToInt32(Console.ReadLine());
//    sum += temp;
//    multiply *= temp;

//    if(temp < min)
//        min = temp;
//    if(max < temp)
//        max = temp;
//}

//Console.WriteLine($"Sum: {sum}, Multiplycation: {multiply}, Min: {min}, Max: {max}");

//Користувач із клавіатури вводить шестизначне число.
//Необхідно перевернути число і відобразити результат. Наприклад, якщо введено 341256, результат 652143.
//int num = Convert.ToInt32(Console.ReadLine());
//if (num < 100000 || 999999 < num)
//    throw new ArgumentException("invalid number");

//int num1 = num / 100000;
//int num2 = num / 10000 % 10;
//int num3 = num / 1000 % 10;
//int num4 = num / 100 % 10;
//int num5 = num / 10 % 10;
//int num6 = num % 10;

//int result = num6 * 100000 + num5 * 10000 + num4 * 1000 + num3 * 100 + num2 * 10 + num1;
//Console.WriteLine(result);

// Користувач вводить із клавіатури межі числового діапазону.
// Потрібно показати всі числа Фібоначчі з цього діапазону.
// Числа Фібоначчі — елементи числової послідовності, в якій перші два числа дорівнюють
// 0 і 1, а кожне наступне число дорівнює сумі двох попередніх чисел.
// Наприклад, якщо вказано діапазон 0-20, результат буде: 0, 1, 1, 2, 3, 5, 8, 13
//int start = Convert.ToInt32(Console.ReadLine());
//int end = Convert.ToInt32(Console.ReadLine());
//int num0 = 0;
//int num1 = 1;

//while(num0 <= end)
//{
//    if(num0 >= start)
//        Console.WriteLine(num0);
//    int next = num0 + num1;
//    num0 = num1;
//    num1 = next;
//}

//Дано цілі додатні числа A і B (A < В).
//Вивести всі цілі числа від A до B включно;
//кожне число повинно виводитися в новому рядку;
//при цьому кожне число повинно виводитися кількість разів, що дорівнює його значенню.
//Наприклад: якщо А = 3, а В = 7, то програма має сформувати в консолі такий висновок:
//3 3 3
//4 4 4 4
//5 5 5 5 5
//6 6 6 6 6 6
//7 7 7 7 7 7 7
//int start = Convert.ToInt32(Console.ReadLine());
//int end = Convert.ToInt32(Console.ReadLine());
//if(start > end)
//    (start, end) = (end, start);

//for(int i = start; i <= end; i++)
//{
//    for(int j = 0; j < i; j++)
//    {
//        Console.Write($"{i} ");
//    }
//    Console.WriteLine();
//}

//Користувач з клавіатури вводить довжину лінії, символ заповнювач, напрямок лінії
//(горизонтальна, вертикальна). Програма відображає лінію за заданими параметрами.
//Наприклад:
//+++++
//Параметри лінії: горизонтальна лінія, довжина дорівнює п'яти, символ заповнювач +.
//int length = Convert.ToInt32(Console.ReadLine());
//char symbol = Convert.ToChar(Console.ReadLine());
//Console.WriteLine("1. horizontally\n" + "2. vertically");
//int direction = Convert.ToInt32(Console.ReadLine());

//if(direction == 1)
//{
//	for (int i = 0; i < length; i++)
//	{
//        Console.Write(symbol);
//	}
//}

//else if (direction == 2)
//{
//	for (int i = 0; i < length; i++)
//	{
//		Console.WriteLine(symbol);
//	}
//}

// Користувач вводить число N. Програма повинна вивести всі числа від 1 до N,
// які є паліндромами (число читається однаково зліва направо і справа наліво),
// наприклад, для N=200 результатом будуть числа 1, 2, 3, ..., 191.
int N = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= N; i++)
{
    int original = i;
    int reversed = 0;
    while(original > 0)
    {
        int temp = original % 10;
        reversed = reversed * 10 + temp;
        original /= 10;
    }
    if(reversed == i)
        Console.Write($"{i} ");
}

//Користувач вводить натуральне число N. Програма повинна намалювати піраміду з чисел заввишки N,
//де кожен рядок містить числа від 1 до поточного рядка. Наприклад, якщо введено число 4:
//1
//1 2
//1 2 3
//1 2 3 4
//int N = Convert.ToInt32(Console.ReadLine());
//for (int i = 1; i <= N; i++)
//{
//    for (int j = 0; j < i; j++)
//        Console.Write($"{i} ");
//    Console.WriteLine();
//}