// See https://aka.ms/new-console-template for more information
int operationIndex = 0;
double a = 0;
double b = 0;
int[] operationVariants = [1,2,3,4];
void calculation(double a, double b, int operationIndex)
{
    switch (operationIndex)
    {
        case 1:
            Console.WriteLine(a + b);
            break;

        case 2:
            Console.WriteLine(a - b);
            break;

        case 3:
            Console.WriteLine(a * b);
            break;

        case 4:
            try
            {
                Console.WriteLine(a / b);
            }
            catch
            {
                Console.WriteLine("?");
                Environment.Exit(0);
            }
            break;
    }

     
   

}

Console.WriteLine("Hello, user! Welcom to the CES.exe (calculator exeptions simulator)");
Console.WriteLine("Выбирите действие (1-сложение, 2-вычитание, 3-умноженеи, 4-деление)");

String operationIndexStr = Console.ReadLine();

try  
{
    operationIndex = Convert.ToInt32(operationIndexStr);
}
catch when (operationIndex > 4 || Convert.ToInt32(operationIndexStr) < 1)
{
    Console.WriteLine("Операции с таким номером не существует");
    Environment.Exit(0);

}
catch 
{
    Console.WriteLine("Неправильный формат одного из введённых чисел");
    Environment.Exit(0);

}

try
{
    operationIndex = operationVariants[Convert.ToInt32(operationIndexStr)-1];
}
catch
{
    Console.WriteLine("Операции с таким номером не существует");
    Environment.Exit(0);

}

Console.WriteLine("Отлично! Теперь последовательно введите 2 числа");

try
{
    a = Convert.ToDouble(Console.ReadLine());
}
catch
{
    Console.WriteLine("Неправильный формат одного из введённых чисел");
    Environment.Exit(0);
}
try
{
    b = Convert.ToDouble(Console.ReadLine());
}
catch
{
    Console.WriteLine("Неправильный формат одного из введённых чисел");
    Environment.Exit(0);
}

calculation(a, b, operationIndex);