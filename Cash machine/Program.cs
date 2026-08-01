// Запись всех возможных купюр
int[] GetDenominations()
{
    const int bill5000 = 5000;
    const int bill2000 = 2000;
    const int bill1000 = 1000;
    const int bill500 = 500;
    const int bill100 = 100;
    const int bill50 = 50;

    int[] bills = new int[] {bill5000, bill2000, bill1000, bill500, bill100, bill50};
    
    return bills;
}

// Вычисления сколько и каких купюр нужно выдать
int[] CalculateNotes(int amount, int[] denominations, out int cash)
{
    cash = 0;
    int[] quantityOfBill = new int[denominations.Length]; 
    
    for (int i = 0; i < denominations.Length; i++)
    {
        int temp = amount / denominations[i];
        quantityOfBill[i] = temp;
        amount -= temp * denominations[i];
    }

    if (amount != 0)
    {
        cash = amount;
    }
    
    return quantityOfBill;
}

// Вывод всех вычислений
void PrintResult(int amount, int cash, int[] denominations, int[] notes)
{
    Console.WriteLine($"Выдаём {amount} рублей:");
    
    for (int i = 0; i < denominations.Length; i++)
    {
        if (notes[i] != 0)
        {
            Console.WriteLine($"{denominations[i]} руб * {notes[i]}");
        }
    }

    if (cash != 0)
    {
        IsValidAmount(cash);
    }
}

/*
 * Вывода остаточных средств, которые нельзя выдать купюрами
 * Вообще-то в этом коде излишне, т.к. всего используется всего 1 раз, но
 * если было бы 2 и более, то желательно
*/
void IsValidAmount(int amount)
{
    Console.WriteLine();
    Console.WriteLine($"Осталось {amount} рублей, которые купюрами не выдать");
}

void Main()
{   
    // Проверка ввода
    string input;
    int yourAmount;
    while (true)
    {
        Console.Write($"Введите сумму: ");
        input = (Console.ReadLine());
        Console.WriteLine();

        if (!int.TryParse(input, out yourAmount))
        {
            Console.WriteLine("Ошибка! Вы ввели не число");
            continue;
        }

        if (yourAmount < 1 || yourAmount > 10000)
        {
            Console.WriteLine($"Ошибка! Значение не попадает в диапазон от 1 до 10000");
            continue;
        }

        break;
    }
    
    // Запуск всех функций
    int[] endOfCalculateNotes = CalculateNotes(yourAmount, GetDenominations(), out int cash);
    PrintResult(yourAmount, cash, GetDenominations(), endOfCalculateNotes);
}

Main();