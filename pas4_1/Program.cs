using MyFrac = (long nom, long denom);
// наш кортежик
class Program
{
    // задання правильного вигляду дробу

    static string MyFracToString(MyFrac f) => $"{f.nom} / {f.denom}";
    
    // знаходження НСД/GCD найб спіл діл / greatest common divisor (через метод з остачею від ділення)
    static long Gcd(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0) 
        {
            long t = b; 
            b = a % b; 
            a = t; 
        }
        return a;
    }
    // Нормалізування дробу)
    static MyFrac Normalize(MyFrac f)
    {
        if (f.denom == 0) return f;
        long g = Gcd(f.nom, f.denom);
        long nom = f.nom / g, denom = f.denom / g;
        if (denom < 0) { nom = -nom; denom = -denom; }
        return (nom, denom);
    }
    // формує рядкове подання дробу з кортежа f з виділеною цілою частиною;
    static string ToStringWithIntPart(MyFrac f)
    {
        f = Normalize(f);
        long nom = Math.Abs(f.nom);
        long intPart = nom / f.denom;
        long fracNom = nom % f.denom;
        string sign = f.nom < 0 ? "-" : "";
        return $"{sign}({intPart} + {fracNom}/{f.denom})";
    }
    //формує дійсне значення дробу f
    static double DoubleValue(MyFrac f) => (double)f.nom / f.denom;

    //рахує суму двох дробів f1+f2
    static MyFrac Plus(MyFrac f1, MyFrac f2) =>
        Normalize((f1.nom * f2.denom + f1.denom * f2.nom, f1.denom * f2.denom));

    //рахує різницю двох дробів f1–f2.  
    static MyFrac Minus(MyFrac f1, MyFrac f2) =>
        Normalize((f1.nom * f2.denom - f1.denom * f2.nom, f1.denom * f2.denom));

    //рахує добуток двох дробів f1*f2.  
    static MyFrac Multiply(MyFrac f1, MyFrac f2) =>
        Normalize((f1.nom * f2.nom, f1.denom * f2.denom));

    //рахує частку двох дробів f1/f2; 
    static MyFrac Divide(MyFrac f1, MyFrac f2) =>
        Normalize((f1.nom * f2.denom, f1.denom * f2.nom));

    //рахує, користуючись вищезгаданими методами,
    //суму 1/(1*2)+1/(2*3)+1/(3*4)+...+1/(n*(n+1)) як дріб
    static MyFrac CalcExpr1(int n)
    {
        MyFrac sum = (0, 1);
        for (int k = 1; k <= n; k++)
            sum = Plus(sum, (1, (long)k * (k + 1)));
        return sum;
    }

    //рахує, користуючись вищезгаданими методами,
    //добуток (1–1/4)*(1–1/9)*(1–1/16)*…*(1–1/n2) як дріб.
    static MyFrac CalcExpr2(int n)
    {
        MyFrac product = (1, 1);
        for (int k = 2; k <= n; k++)
            product = Multiply(product, ((long)k * k - 1, (long)k * k));
        return product;
    }
    //виводить підказку і зчитує одне ціле число з клавіатури.
    static long ReadLong(string prompt)
    {
        Console.Write(prompt);
        return long.Parse(Console.ReadLine()!);
    }
    // Зчитує повний дріб 
    static MyFrac ReadFrac(string name)
    {
        Console.WriteLine($"--- Введення дробу {name} ---");
        long nom = ReadLong($"  Чисельник: ");
        long denom = ReadLong($"  Знаменник: ");
        return (nom, denom);
    }
    //  виводить підпис і дріб в одному рядку.
    static void PrintFrac(string label, MyFrac f)
    {
        Console.WriteLine($"{label} = {MyFracToString(f)}");
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        MyFrac f1 = ReadFrac("f1");
        MyFrac f2 = ReadFrac("f2");

        bool running = true;
        while (running)
        {
            PrintFrac("\nf1", f1);
            PrintFrac("f2", f2);
            Console.WriteLine("\n 1  — Нормалізувати f1 і f2");
            Console.WriteLine(" 2  — Ціла частина f1 і f2");
            Console.WriteLine(" 3  — f1 + f2");
            Console.WriteLine(" 4  — f1 - f2");
            Console.WriteLine(" 5  — f1 * f2");
            Console.WriteLine(" 6  — f1 / f2");
            Console.WriteLine(" 7  — DoubleValue f1 і f2");
            Console.WriteLine(" 8  — CalcExpr1(n)");
            Console.WriteLine(" 9  — CalcExpr2(n)");
            Console.WriteLine(" 10 — Ввести нові дроби");
            Console.WriteLine(" 0  — Вийти");
            Console.Write("Ваш вибір: ");
            string input = Console.ReadLine()!.Trim(); // ! - ігнорування нуля)  
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    PrintFrac("Normalize(f1)", Normalize(f1));
                    PrintFrac("Normalize(f2)", Normalize(f2));
                    break;

                case "2":
                    Console.WriteLine($"f1 з цілою частиною: {ToStringWithIntPart(f1)}");
                    Console.WriteLine($"f2 з цілою частиною: {ToStringWithIntPart(f2)}");
                    break;

                case "3":
                    PrintFrac("f1 + f2", Plus(f1, f2));
                    break;

                case "4":
                    PrintFrac("f1 - f2", Minus(f1, f2));
                    break;

                case "5":
                    PrintFrac("f1 * f2", Multiply(f1, f2));
                    break;

                case "6":
                    PrintFrac("f1 / f2", Divide(f1, f2));
                    break;

                case "7":
                    Console.WriteLine($"DoubleValue(f1) = {DoubleValue(f1):F6}");
                    Console.WriteLine($"DoubleValue(f2) = {DoubleValue(f2):F6}");
                    break;

                case "8":
                    Console.Write("Введіть n: ");
                    int n1 = int.Parse(Console.ReadLine()!);
                    MyFrac r1 = CalcExpr1(n1);
                    MyFrac e1 = Normalize((n1, n1 + 1));
                    Console.WriteLine($"CalcExpr1({n1})  = {MyFracToString(r1)}");
                    Console.WriteLine($"Очікується       = {MyFracToString(e1)}");
                    Console.WriteLine($"Збігається: {MyFracToString(r1) == MyFracToString(e1)}");
                    break;

                case "9":
                    Console.Write("Введіть n (>= 2): ");
                    int n2 = int.Parse(Console.ReadLine()!);
                    if (n2 < 2)
                    {
                        Console.WriteLine("n має бути >= 2!");
                        break;
                    }
                    MyFrac r2 = CalcExpr2(n2);
                    MyFrac e2 = Normalize((n2 + 1, 2 * n2));
                    Console.WriteLine($"CalcExpr2({n2})  = {MyFracToString(r2)}");
                    Console.WriteLine($"Очікується       = {MyFracToString(e2)}");
                    Console.WriteLine($"Збігається: {MyFracToString(r2) == MyFracToString(e2)}");
                    break;

                case "10":
                    f1 = ReadFrac("f1");
                    f2 = ReadFrac("f2");
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Чао!");
                    break;

                default:
                    Console.WriteLine("Невідома команда, спробуйте ще раз.");
                    break;
            }
        }
    }
}