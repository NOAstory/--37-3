using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] array1 = { "1", "2", "1" };
        string[] array2 = { "3", "2" };

        List<string> result = CombineArraysWithoutDuplicates(array1, array2);

        Console.WriteLine("Результат: {" + string.Join(", ", result) + "}");
    }

    static List<string> CombineArraysWithoutDuplicates(string[] array1, string[] array2)
    {

        Dictionary<string, bool> uniqueItems = new Dictionary<string, bool>();

        AddUniqueItems(uniqueItems, array1);
        AddUniqueItems(uniqueItems, array2);

        return new List<string>(uniqueItems.Keys);
    }

    static void AddUniqueItems(Dictionary<string, bool> targetDictionary, string[] sourceArray)
    {
        foreach (string item in sourceArray)
        {
            if (targetDictionary.ContainsKey(item) == false)
            {
                targetDictionary.Add(item, true);
            }
        }
    }
}