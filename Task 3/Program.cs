Console.WriteLine("TASK3 :Data type and type conversion ");
// Step 1: Declare and initialize variables of different data types
byte byteVar = 25;
short shortVar = 30;
int intVar = 50;
long longVar = 12378L;
float floatVar = 3.14F;
double doubleVar = 9.81;
decimal decimalVar = 13.46M;
char charVar = 'A';
bool boolVar = true;

// Step 2: Convert integer value 42 to a string
int number = 42;
string stringFromInt = number.ToString();

// Step 3: Convert string "3.14" to a double
string strNumber = "3.14";
double doubleFromString = Convert.ToDouble(strNumber);
        
Console.WriteLine($"byte: {byteVar}");
Console.WriteLine($"short: {shortVar}");
Console.WriteLine($"int: {intVar}");
Console.WriteLine($"long: {longVar}");
Console.WriteLine($"float: {floatVar}");
Console.WriteLine($"double: {doubleVar}");
Console.WriteLine($"decimal: {decimalVar}");
Console.WriteLine($"char: {charVar}");
Console.WriteLine($"bool: {boolVar}");
Console.WriteLine($"Integer 42 converted to string: {stringFromInt}");
Console.WriteLine($"String '3.14' converted to double: {doubleFromString}");