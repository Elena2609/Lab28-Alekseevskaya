
Console.WriteLine();

int count = ReadIntInRange("Количество элементов (0–20): ", 0, 20);
int[] numbers = new int[count];
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = ReadIntInRange($"Элемент {i}: ", -100, 100);
}
int target = ReadIntInRange("Какое число найти: ", -100, 100);

int linearInSource = LinearSearch(numbers, target);

int[] bubbleSorted = CopyArray(numbers);
int[] selectionSorted = CopyArray(numbers);

BubbleSort(bubbleSorted);
SelectionSort(selectionSorted);

int linearInSorted = LinearSearch(bubbleSorted, target);

int binaryInSorted = BinarySearchFirst(bubbleSorted, target);

Console.WriteLine(">>> Поиск и сортировка <<<");
Console.WriteLine();
Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");
Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
Console.WriteLine($"Исходный массив после сортировок: [{string.Join(" ", numbers)}]");
Console.WriteLine();

PrintSearchResult("Линейный поиск в исходном массиве", linearInSource);
PrintSearchResult("Линейный поиск в отсортированном массиве", linearInSorted);
PrintSearchResult("Двоичный поиск в отсортированном массиве", binaryInSorted);

//2. Исходный массив и его копия
int[] CopyArray(int[] numbers)
{
    int[] copy = new int[numbers.Length];

    for (int i = 0; i < numbers.Length; i++)
    {
        copy[i] = numbers[i];
    }

    return copy;
}


//3. Линейный поиск
int LinearSearch(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }
    return -1;
}


//4. Двоичный поиск
int BinarySearchFirst(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;
    int result = -1;

    while (left <= right)
    {
        int middle = left + (right - left) / 2;

        if (numbers[middle] == target)
        {
            result = middle;
            right = middle - 1;
        }
        else if (numbers[middle] < target)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }
    return result;
}

//5. Пузырьковая сортировка
void BubbleSort(int[] numbers)
{
    for (int pass = 0; pass < numbers.Length - 1; pass++)
    {
        bool swapped = false;

        for (int i = 0; i < numbers.Length - 1 - pass; i++)
        {
            if (numbers[i] > numbers[i + 1])
            {
                int temp = numbers[i];
                numbers[i] = numbers[i + 1];
                numbers[i + 1] = temp;
                swapped = true;
            }
        }
        if (!swapped)
        {
            break;
        }
    }
}


//6. Сортировка выбором
void SelectionSort(int[] numbers)
{
    for (int i = 0; i < numbers.Length - 2; i++)
    {
        int minIndex = i;
        for (int j = i + 1; j < numbers.Length; j++)
        {
            if (numbers[j] < numbers[minIndex])
            {
                minIndex = j;
            }
        }
        int temp = numbers[i];
        numbers[i] = numbers[minIndex];
        numbers[minIndex] = temp;
    }
}


//8. Основная часть — «Поиск и сортировка результатов»
int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}


void PrintSearchResult(string title, int index)
{
    if (index == -1)
    {
        Console.WriteLine($"{title}: значение не найдено");
    }
    else
    {
        Console.WriteLine($"{title}: первый индекс {index}");
    }
}

//13. Самостоятельное задание
void BubbleSortDescending(int[] numbers)
{
    for (int pass = 0; pass < numbers.Length - 1; pass++)
    {
        bool swapped = false;

        for (int i = 0; i < numbers.Length - 1 - pass; i++)
        {
            if (numbers[i] < numbers[i + 1])
            {
                int temp = numbers[i];
                numbers[i] = numbers[i + 1];
                numbers[i + 1] = temp;
                swapped = true;
            }
        }
        if (!swapped)
        {
            break;
        }
    }
} 

int[] descendingSorted = CopyArray(numbers);
BubbleSortDescending(descendingSorted);

Console.WriteLine();
Console.WriteLine($"Сортировка по убыванию: [{string.Join(" ", descendingSorted)}]");