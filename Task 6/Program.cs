Console.WriteLine("TASK6 : Generic Collection");

// Creating a List<string> containing the names of 3 favorite fruits
List<string> fruits = new List<string>() { "Grapes", "Mango", "Banana" };

// Adding a new fruit to the list
fruits.Add("Orange");

// Removing one fruit from the list
fruits.Remove("Banana");

// Print all fruits in the list using a foreach loop
Console.WriteLine("Fruits in the list:");
foreach (string fruit in fruits)
{
     Console.WriteLine(fruit);
}
// Create a Dictionary<int, string> where keys are fruit IDs (1, 2, 3)
Dictionary<int, string> fruitDict = new Dictionary<int, string>()
{
    { 1, "Grapes" },
    { 2, "Mango" },
    { 3, "Orange" }
};

// Adding a new entry to the dictionary
fruitDict.Add(4, "Banana");

// Print all key-value pairs
Console.WriteLine("Fruit Dictionary:");
foreach (KeyValuePair<int, string> pair in fruitDict)
{
    Console.WriteLine($"ID: {pair.Key}, Fruit: {pair.Value}");
}