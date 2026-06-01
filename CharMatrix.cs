using System;

// Клас інкапсулює двовимірний масив символів.
// Індексатор повертає рядок з елементів заданого рядка масиву.
// Властивість повертає кількість приголосних літер у масиві.
class CharMatrix
{
    private char[,] _matrix;
    private int _rows;
    private int _cols;

    // Конструктор
    public CharMatrix(char[,] matrix)
    {
        _rows = matrix.GetLength(0);
        _cols = matrix.GetLength(1);
        _matrix = (char[,])matrix.Clone();
    }

    // Індексатор: повертає рядок, складений з елементів заданого рядка масиву
    public string this[int rowIndex]
    {
        get
        {
            if (rowIndex < 0 || rowIndex >= _rows)
            {
                Console.WriteLine($"Помилка: індекс {rowIndex} виходить за межі масиву (0..{_rows - 1})");
                return string.Empty;
            }

            string result = "";
            for (int col = 0; col < _cols; col++)
                result += _matrix[rowIndex, col];

            return result;
        }
    }

    // Властивість (тільки читання): кількість приголосних літер у масиві
    public int ConsonantCount
    {
        get
        {
            string vowels = "aeiouаеєиіїоуюяAEIOUАЕЄИІЇОУЮЯ";
            int count = 0;

            for (int r = 0; r < _rows; r++)
                for (int c = 0; c < _cols; c++)
                {
                    char ch = _matrix[r, c];
                    if (char.IsLetter(ch) && !vowels.Contains(ch))
                        count++;
                }

            return count;
        }
    }

    // Допоміжний метод для виводу масиву
    public void Print()
    {
        Console.WriteLine("Масив:");
        for (int r = 0; r < _rows; r++)
        {
            for (int c = 0; c < _cols; c++)
                Console.Write(_matrix[r, c] + " ");
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        // Тестовий масив 3x4
        char[,] data = {
            { 'H', 'e', 'l', 'o' },
            { 'W', 'o', 'r', 'l' },
            { 'C', 's', 'h', 'p' }
        };

        CharMatrix matrix = new CharMatrix(data);
        matrix.Print();

        Console.WriteLine();

        // Тест індексатора — коректні індекси
        for (int i = 0; i < 3; i++)
            Console.WriteLine($"Рядок [{i}]: \"{matrix[i]}\"");

        Console.WriteLine();

        // Тест індексатора — вихід за межі
        Console.WriteLine($"Рядок [5]: \"{matrix[5]}\"");

        Console.WriteLine();

        // Тест властивості
        Console.WriteLine($"Кількість приголосних: {matrix.ConsonantCount}");
    }
}