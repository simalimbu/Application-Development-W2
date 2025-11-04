Console.WriteLine("Task 4: Arrays");

        int[] favoriteNumbers = { 2, 7, 55, 75, 10 };
        Array.Sort(favoriteNumbers);
        Array.Reverse(favoriteNumbers);

        Console.WriteLine("Reversed sorted array:");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine(favoriteNumbers[i]);
        }
        int searchNum = 75;
        int index = Array.IndexOf(favoriteNumbers, searchNum);
            Console.WriteLine($"The number {searchNum} is at index {index} in the array.");