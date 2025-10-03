namespace hw2.Prikol;

    public class SimpleProcessor
    {
        // ьез LINQ
        public void PrintPositiveNumbers(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return;

            // Логика сортировки — только если реально нужна
            Array.Sort(numbers);

            foreach (var number in numbers)
            {
                if (number > 0)
                    Console.WriteLine(number);
            }
        }

        // переписал без трайкетч
        
        public int Divide(int a, int b)
        {
            if (b == 0)
                return 0;

            return a / b;
        }
    }
