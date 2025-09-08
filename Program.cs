using System;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Net.NetworkInformation;
namespace Program {
    class Program {
        static void Main(string[] args) {
            //double a = 10;
            //double b = 3;
            //double c = a / b;
            //Console.WriteLine(c);
            //double x = 10 / 3;
            //Console.WriteLine(x);


            //int x1  = 4;
            //int y1 = ++x1;
            //Console.WriteLine($"x1 - {x1} , y1 - {y1}");

            //int x2 = 4;
            //int y2 = x2++;
            //Console.WriteLine($"x2 - {x2} , y2 - {y2}");

            //int x = 1;
            //Console.WriteLine(x++ + ++x);

            //Console.WriteLine((10/5)*2);
            //bool x1 = (5 > 6) || (4 < 7); // или
            //bool x2 = (5 > 6) && (4 < 7); //и

            //double number = 4.435435345;
            //Console.WriteLine
            //    ($"{number:F2}");
            //Console.WriteLine
            //    ($"{number:C}"); 
            //Console.WriteLine
            //    ($"{number:P}");


            //int number = Convert.ToInt32(Console.ReadLine());
            //if   (number > 0) {
            //    Console.WriteLine("Число положительное: ");

            //}else {
            //    Console.WriteLine("число отрицательное ");

            //}


            //int x = 3;
            //int y = 2;
            //int z = (x > y) ? (x + y) : (x - y);


            //Console.Write("Введите вашу игру: ");
            //string input = Console.ReadLine().ToLower();
            //switch (input) {
            //    case "dote2":
            //        Console.WriteLine("Ваша игра - Dota2");
            //        break;
            //    case "minecraft":
            //        Console.WriteLine("Ваша игра - Minecraft");
            //        break;
            //    default:
            //        Console.WriteLine("Игра не найдена");
            //        break;

            //}

            //Задача 1
            //Console.Write("Введите целое число:");
            //string input = Console.ReadLine();
            //int number = Convert.ToInt32(input);

            //if (number % 2 == 0 )
            //{
            //    Console.WriteLine($"Число {number} чётное ");
            //}
            //else 
            //{
            //    Console.WriteLine($"Число {number} не чётное");
            //}

            //задание 2
            //Console.Write("Введиете пороль: ");
            //string input1 = Console.ReadLine();
            //Console.Write("Повторите пароль: ");
            //string input2 = Console.ReadLine();

            //if (input1 == input2) {
            //    Console.WriteLine("Пароль совпадает");

            //}
            //else {
            //    Console.WriteLine("Пароль не совпадает");

            //}

            ////Задание 3
            //Console.Write("Введите целое положительное четырёхзначное число: ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //int i1 = number / 1000;
            //int i2 = (number / 100) % 10;
            //int i3 = (number / 10) % 10;
            //int i4 = number % 10;
            //if (i1 + i4 == i2 - i3)
            //{
            //    Console.WriteLine(true);
            //}
            //else
            //{
            //    Console.WriteLine(false);
            //}

            //задание4
            //Console.Write("Введите свой возраст: ");
            //int age = Convert.ToInt32(Console.ReadLine());
            //if (age >= 18)
            //{
            //    Console.WriteLine("Доступ разрешен");
            //}
            //else{
            //    Console.WriteLine("Доступ запрещен");

            //}

            //Задание 5 
            //Console.WriteLine("Введите целое число: ");
            //int number1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Введите целое число: ");
            //int number2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine();
            //if (number1 < number2)
            //{
            //    Console.WriteLine(number1);
            //}
            //else
            //{
            //    Console.WriteLine(number2);
            //}

            //задание 6
            //Console.WriteLine("Введите первое число: ");
            //int number1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Введите знак: ");
            //string znak = Console.ReadLine();
            //Console.WriteLine("Введите второе число:");
            //int number2 = Convert.ToInt32(Console.ReadLine());

            //switch(znak){
            //    case "+":
            //        Console.WriteLine($"{number1} + {number2} = {number1 + number2}");
            //        break;
            //    case "*":
            //        Console.WriteLine($"{number1} * {number2} = {number1 * number2}");
            //        break;
            //    case "-":
            //        Console.WriteLine($"{number1} - {number2} = {number1 - number2}");
            //        break;
            //    case "/":
            //        Console.WriteLine($"{number1} / {number2} = {number1 / number2}");
            //        break;
            //}

            //Задание 7 
            //Console.WriteLine("Введите второе цифр:");
            //int number = Convert.ToInt32(Console.ReadLine());

            //switch (number)
            //{
            //    case 1:
            //        Console.WriteLine("Понедельник");
            //        break;
            //    case 2:
            //        Console.WriteLine("Вторник");
            //        break;
            //    case 3:
            //        Console.WriteLine("Среда");
            //        break;
            //    case 4:
            //        Console.WriteLine("Четверг");
            //        break;
            //    case 5:
            //        Console.WriteLine("Пятница");
            //        break;
            //    case 6:
            //        Console.WriteLine("Суббота");
            //        break;
            //    case 7:
            //        Console.WriteLine("Воскресень");
            //        break;
            //}

            //Задание8
            //Console.WriteLine("Введите первое число: ");
            //int number1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Введите знак: ");
            //string znak = Console.ReadLine();
            //Console.WriteLine("Введите второе число:");
            //int number2 = Convert.ToInt32(Console.ReadLine());

            //switch (znak)
            //{
            //    case "+":
            //        Console.WriteLine($"{number1} + {number2} = {number1 + number2}");
            //        break;
            //    case "*":
            //        Console.WriteLine($"{number1} * {number2} = {number1 * number2}");
            //        break;
            //    case "-":
            //        Console.WriteLine($"{number1} - {number2} = {number1 - number2}");
            //        break;
            //    case "/":
            //        Console.WriteLine($"{number1} / {number2} = {number1 / number2}");
            //        break;
            //}

            //задание9
            //Console.WriteLine("Введите число: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //switch (number)
            //{
            //    case 1:
            //        Console.WriteLine("Лёгкий");
            //        break;
            //    case 2:
            //        Console.WriteLine("Средний");
            //        break;
            //    case 3:
            //        Console.WriteLine("Сложный");
            //        break;
            //}

            //            //задание10
            //            namespace Program  //  это область, где находится код программы.
            //    {
            //        internal class Program  // Определяет класс Program. слово "internal" означает, что класс доступен только внутри текущего проекта.
            //        {
            //            static int health = 100;  //  целое число health (здоровье).

            //            static void Main(string[] args)  // точка входа, откуда начинается выполнение.
            //            {
            //                Console.WriteLine($"Здоровье персонажа: {health}");  // Выводит на экран текущее значение здоровья.
            //                TakeDamage(30);  // Вызывает метод TakeDamage с параметром 30 — имитирует получение урона.
            //            }

            //            static void TakeDamage(int damage)  // Метод, который принимает урон и уменьшает здоровье.
            //            {
            //                health -= damage;  // Уменьшает значение health на величину damage.
            //                Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}.");  // Выводит сообщение о получении урона и новом значении здоровья.
            //            }
            //        }
            //    }

            //задание 11
            //Console.WriteLine("Введите класс: ");   
            //string clas = Console.ReadLine().ToLower();
            //Console.WriteLine(clas switch
            //{
            //    "войн" => "ближний",
            //    "паладин" => "ближний",
            //    "варвар" => "ближний",
            //    "разбойник" => "ближний",
            //    "маг" => "дальнобойцик",
            //    "охотник" => "дальнобойцик",
            //    "друинд" => "дальнобойцик",
            //    "жрец" => "дальнобойцик"
            //});

            //Задание 12
            //Console.WriteLine("Введите первое число: ");
            //int number1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Введите второе число: ");
            //int number2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Введите третье число: ");
            //int number3 = Convert.ToInt32(Console.ReadLine());
            //int summs = 0;

            //if (number1 > 0)
            //{
            //    summs += number1;
            //}
            //if (number2 > 0)
            //{
            //    summs += number2;
            //}
            //if  (number3 > 0)
            //{
            //    summs += number3;
            //}

            //    Console.WriteLine(summs);

            //Задание 13
            Console.WriteLine("Вам даноо два пути.Путь А и Путь В. Какой вы выберете?");
            Console.WriteLine();
            string A = Console.ReadLine();
            Console.WriteLine();
            if(A == "A")
            {    Console.WriteLine("Вы выбрали путь А. На этом пути вы встречаете дракона. Сможите ли вы ответить на его загадку? ");
                Console.WriteLine();
                Console.WriteLine("Дракон говорит: Кто не дышит, но живет; хоть не нужно — много пьет; и в жизни, и в смерти тело как лед.");
                Console.WriteLine();
                string otvet = Console.ReadLine();
                switch (otvet)
                {
                    case "рыба":
                        Console.WriteLine("МОЛОДЕЦ! это правельный ответ. Дракон открывает тебе дверь в следующию комнату.");
                        break;
                    default:
                        Console.WriteLine("К сожалению ты ошибся ХА-ХА-ХА. ДРАКОН ВАС СХАВАЛ");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Вы выбрали путь В. На этом пути вы попадаете в тёмную комнату с двумя дверями. Какую дверь вы выберете?");
                Console.WriteLine();
                Console.WriteLine("Вы можете выбрать только одну из дверей. Если вы выберете правильно, получите сокровища. Если нет, попадете в ловушку");
                Console.WriteLine();
                int otvet2 = Convert.ToInt32(Console.ReadLine());
                switch (otvet2)
                {
                    case 1:
                        Console.WriteLine("Да ты везунчик. Именно за это дверью скрывались сокровища Dungeon Master’а. ");
                        break;
                    case 2:
                        Console.WriteLine("О НЕЕЕТ ТЫ ПОПАЛ В ЛОВУШКУ С ЯДОВИТЫМИ ШИПАМ. ХА-ХА-ХА");
                        break;
                }
            }
        }
    }
}