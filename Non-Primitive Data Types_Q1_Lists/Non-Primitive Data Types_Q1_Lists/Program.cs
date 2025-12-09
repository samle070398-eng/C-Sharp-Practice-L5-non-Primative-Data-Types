

//1
List<string> names = new List<string>();
names.Add("Alice");
names.Add("Bob");
names.Add("Charlie");
names.Add("David");
names.Add("Eve");
Console.WriteLine("List of names:");
foreach (string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine();

//2
string thirdName = names[2];
Console.WriteLine($"The name in the 3rd position is: {thirdName}");
Console.WriteLine();

//3
names.RemoveAt(1); // 2nd position = index 1
Console.WriteLine("List after removing 2nd position:");
foreach (string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine();

//4
names.Add("Frank");
Console.WriteLine("List after adding 'Frank':");
foreach (string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine();


//5
int listLength = names.Count;
Console.WriteLine($"The length of the list is: {listLength}");
Console.WriteLine();

//6
string nameToCheck = "Charlie";
bool exists = names.Contains(nameToCheck);
Console.WriteLine($"Does '{nameToCheck}' exist in the list? {exists}");
Console.WriteLine();

//7
string nameToFind = "David";
int index = names.IndexOf(nameToFind);
Console.WriteLine($"The index of '{nameToFind}' is: {index}");
Console.WriteLine();

//8
names.Insert(2, "Grace"); // Insert at index 2 (3rd position)
Console.WriteLine("List after inserting 'Grace' at 3rd position:");
foreach (string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine();

//9
names.Sort();
Console.WriteLine("Part 9: Sorted list:");
foreach (string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine();

//10
names.Add("Alice"); // Add another Alice
int lastIndex = names.FindLastIndex(n => n == "Alice");
Console.WriteLine($"Last index of 'Alice' is: {lastIndex}");
Console.WriteLine("Current list for reference:");
foreach (string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine();

//11
names.Clear();
Console.WriteLine("List after clearing (should be empty):");
Console.WriteLine($"Number of items in list: {names.Count}");
if (names.Count == 0)
{
    Console.WriteLine("The list is empty!");
}
Console.WriteLine();

//12
List<object> mixedList = new List<object>();
mixedList.Add("Apple");
mixedList.Add(42);
mixedList.Add("Banana");
mixedList.Add(100);
mixedList.Add("Cherry");
mixedList.Add(3.14);

Console.WriteLine("Mixed list of strings and integers:");
foreach (object item in mixedList)
{
    Console.WriteLine(item);
}

//13
Console.WriteLine("\nAlternative: Separate lists for strings and integers:");
List<string> stringList = new List<string> { "Apple", "Banana", "Cherry" };
List<int> intList = new List<int> { 42, 100, 200 };

Console.WriteLine("String list:");
foreach (string item in stringList)
{
    Console.WriteLine(item);
}

Console.WriteLine("Integer list:");
foreach (int item in intList)
{
    Console.WriteLine(item);
}
