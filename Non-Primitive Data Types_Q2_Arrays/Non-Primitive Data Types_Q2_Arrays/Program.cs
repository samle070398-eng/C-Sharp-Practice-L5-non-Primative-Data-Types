
//1
string[] countries = new string[5] { "USA", "Canada", "UK", "Australia", "Japan" };
Console.WriteLine("Array of countries:");
foreach (string country in countries)
{
    Console.WriteLine(country);
}
Console.WriteLine();


//2
string thirdCountry = countries[2];
Console.WriteLine($"The country in the 3rd position is: {thirdCountry}");
Console.WriteLine();

//3
string[] countriesWithoutSecond = new string[4];
int indexToRemove = 1;
int newIndex = 0;

for (int i = 0; i < countries.Length; i++)
{
    if (i != indexToRemove)
    {
        countriesWithoutSecond[newIndex] = countries[i];
        newIndex++;
    }
}

Console.WriteLine("Array after 'removing' 2nd position:");
foreach (string country in countriesWithoutSecond)
{
    Console.WriteLine(country);
}
Console.WriteLine();
string[] countriesWithoutSecondAlt = countries.Where((country, index) => index != 1).ToArray();
Console.WriteLine("Alternative approach using LINQ:");
foreach (string country in countriesWithoutSecondAlt)
{
    Console.WriteLine(country);
}
Console.WriteLine();

//4
countries[2] = "France";
Console.WriteLine("Array after replacing 3rd position with 'France':");
foreach (string country in countries)
{
    Console.WriteLine(country);
}
Console.WriteLine();

//5
int arrayLength = countries.Length;
Console.WriteLine($"The length of the array is: {arrayLength}");
Console.WriteLine();

//6
string countryToCheck = "Canada";
bool exists = Array.Exists(countries, country => country == countryToCheck);
Console.WriteLine($"Does '{countryToCheck}' exist in the array? {exists}");
bool existsAlt = countries.Contains(countryToCheck);
Console.WriteLine($"Using Contains(): Does '{countryToCheck}' exist? {existsAlt}");
Console.WriteLine();

//7
string countryToFind = "Australia";
int index = Array.IndexOf(countries, countryToFind);
Console.WriteLine($"The index of '{countryToFind}' is: {index}");
string nonExistentCountry = "Mars";
int nonExistentIndex = Array.IndexOf(countries, nonExistentCountry);
Console.WriteLine($"Index of '{nonExistentCountry}' (doesn't exist): {nonExistentIndex}");