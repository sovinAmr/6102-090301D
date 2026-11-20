using System.Diagnostics;

namespace Lab2Ivliev
{
    internal class Program
    {
        public static double VvodLaba1(string n)
        {
            double a = 0;
            bool result = false;
            while (result == false)
            {
                Console.Write("Введите {0,1:2f} число: ",n);
                string astr = Console.ReadLine();
                result = double.TryParse(astr, out a);
                if (result == false)
                {
                    Console.WriteLine("Пожалуйста, введите {0,1:2f} число ещё раз клавишами цифр",n);
                }
            }
            return a;
        }
        public static double Function(double a, double b)
        {
            double sinA = Math.Sin(a);
            double cosB = Math.Cos(b);
            double sinA2 = Math.Pow(sinA, 2);
            double cosB3 = Math.Pow(cosB, 3);
            double sinA3 = Math.Pow(sinA, 3);
            double cosB2 = Math.Pow(cosB, 2);
            if ((sinA3 - cosB2 == 0) || ((sinA2 + cosB3) / (sinA3 - cosB2)) < 0)
            {
                return double.NaN;
            }
            else
            {
                return Math.Sqrt((sinA2 + cosB3) / (sinA3 - cosB2));
            }
        }

        public static void Laba1()
        {
            double f = 0.0;
            bool ts = false;
            while (ts != true)
            {
                double a = VvodLaba1("I");
                double b = VvodLaba1("II");
                f = Function(a, b);
                ts = !double.IsNaN(f);
            }

            f = Math.Round(f, 2);
            Igra(f);
        }

        public static void Igra(double f)
        {
            for (int i = 0; i < 3; i++)
            {
                double ch = 0;
                ch = ControlIgra();
                if (ch == f)
                {
                    Console.WriteLine("Вы угадали");
                    i = 3;
                }
                else if (i < 2)
                {
                    Console.WriteLine("Вы не угадали, попробуйте ещё");
                }
                else
                {
                    Console.WriteLine("Вы не угадали, верное число: " + f);
                }
            }
        }

        public static double ControlIgra()
        {
            double ch = 0;
            while (ch == 0)
            {
                Console.Write("Введите число с точностью 2 знака после запятой: ");
                string astr = Console.ReadLine();
                bool result = double.TryParse(astr, out ch);
                if (result == false)
                {
                    Console.WriteLine("Пожалуйста, введите число ещё раз клавишами цифр и запятой (ноль вводить нельзя)");
                }
            }
            return ch;
        }

        public static int Vihod(int vihod)
        {
            Console.WriteLine("Вы действительно хотите выйти из программы? \nд Да \nн Нет ");
            while (true)
            {
                string otvetnew = Console.ReadLine();
                if (otvetnew == "д")
                {
                    return 1;
                }
                else if (otvetnew == "н")
                {
                    return 0;
                }
                else
                {
                    Console.WriteLine("Повторите, пожалуйста, ввод, Вы ввели неверное значение \nд Да \nн Нет ");
                }
            }
            return 0;
        }

        public static void Author()
        {
            Console.WriteLine("Ивлиев Валерий Павлович 6102-090301D");
        }

        public static int SortMassVvod()
        {
            int n = 0;
            bool flag = false;
            while (true)
            {
                Console.WriteLine("Введите длину массива: ");
                string nstr = Console.ReadLine();
                flag = int.TryParse(nstr, out n);
                if (flag)
                {
                    if (n > 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.Write("Ошибка: длина массива должна быть больше 0. ");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: неверный формат ввода");
                }
            }
            return n;
        }

        public static int[] InitsMass(int n)
        {
            int[] mass = new int[n];
            Random rng = new Random();
            for (int i = 0; i < n; i++)
            {
                mass[i] = rng.Next(0, 101);
            }
            return mass;
        }

        public static int[] NewMass(int[] mass)
        {
            int n = mass.Length;
            int[] mass2 = new int[n];
            for (int i = 0; i < n; i++)
            {
                mass2[i] = mass[i];
            }
            return mass2;
        }

        public static int[] GnomSort(int[] masscopy)
        {
            int n = masscopy.Length;
            for (int i = 1; i < n;)
            {
                if (masscopy[i] < masscopy[i - 1] && i > 1)
                {
                    int h = masscopy[i - 1];
                    masscopy[i - 1] = masscopy[i];
                    masscopy[i] = h;
                    i--;
                }
                else if (masscopy[i] < masscopy[i - 1] && i == 1)
                {
                    int h = masscopy[i - 1];
                    masscopy[i - 1] = masscopy[i];
                    masscopy[i] = h;
                }
                else
                {
                    i++;
                }
            }
            return masscopy;
        }

        public static int[] Shell(int[] masscopy)
        {
            int n = masscopy.Length;
            for (int shag = (n / 2); shag > 0; shag--)
            {
                for (int i = 0; i <= (n - 1 - shag); i++)
                {
                    if (masscopy[i + shag] < masscopy[i])
                    {
                        int h = masscopy[i];
                        masscopy[i] = masscopy[i + shag];
                        masscopy[i + shag] = h;
                    }
                }
            }
            return masscopy;
        }

        public static void PrintMass(int[] mass, string imya)
        {
            int n = mass.Length;
            if (n <= 10)
            {
                for (int i = 0; i < n; i++)
                {
                    Console.Write(mass[i] + " ");
                }
                Console.WriteLine(imya);
            }
            else
            {
                Console.WriteLine("Длина массива больше 10 - вывести его не получится");
            }
        }

        public static void IIIPunktMenu()
        {
            int n = SortMassVvod();
            int[] mass = InitsMass(n);
            int[] masscopy = NewMass(mass);
            int[] masscopy2 = NewMass(mass);
            var stopwatch = Stopwatch.StartNew();
            masscopy = GnomSort(masscopy);
            stopwatch.Stop();
            Console.WriteLine((stopwatch.ElapsedTicks/100)/1000.0 + " миллисекунд - время гномьей сортировки");
            var vremya = Stopwatch.StartNew();
            masscopy2 = Shell(masscopy2);
            vremya.Stop();
            Console.WriteLine((vremya.ElapsedTicks / 100)/1000.0 + " миллисекунд - время сортировки Шелла");
            PrintMass(mass, " - неотсортированный массив");
            PrintMass(masscopy, " - гномья сортировка");
            PrintMass(masscopy2, " - сортировка Шелла");
        }

        public static void Main(string[] args)
        {
            int vihod = 0, menu;
            while (vihod != 1)
            {
                Console.WriteLine("1. Отгадай ответ\n2. Об авторе\n3. Сортировка массива\n4. Выход");
                string vvod = Console.ReadLine();
                bool result = int.TryParse(vvod, out menu);
                if (result == true)
                {
                    switch (menu)
                    {
                        case 1: Laba1(); break;
                        case 2: Author(); break;
                        case 3:
                            {
                                IIIPunktMenu();
                                break;
                            }
                        case 4: vihod = Vihod(vihod); break;
                        default: Console.WriteLine("Введите, пожалуйста, одно из чисел на экране"); break;
                    }
                }
                else
                {
                    Console.WriteLine("Введите, пожалуйста, одно из чисел с экрана");
                }
            }
        }
    }
}
